// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;
using Signaryx.Core.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Services.Processings.AuditEvents
{
    internal partial class AuditEventProcessingService : IAuditEventProcessingService
    {
        private const int MaximumAttempts = 3;
        private readonly IAuditEventService auditEventService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public AuditEventProcessingService(
            IAuditEventService auditEventService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.auditEventService = auditEventService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<AuditEvent> RecordAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateAuditEventIsNotNull(auditEvent);

            for (int attempt = 1; ; attempt++)
            {
                List<AuditEvent> auditEvents =
                    await this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                        auditEvent.SigningSessionId, cancellationToken);

                AuditEvent recordedAuditEvent = auditEvents.FirstOrDefault(existing =>
                    existing.Type == auditEvent.Type
                        && existing.ParticipantId == auditEvent.ParticipantId);

                if (recordedAuditEvent is not null)
                {
                    return recordedAuditEvent;
                }

                AuditEvent linkedAuditEvent =
                    await LinkAuditEventAsync(auditEvent, auditEvents);

                try
                {
                    return await this.auditEventService.AddAuditEventAsync(
                        linkedAuditEvent, cancellationToken);
                }
                catch (AuditEventDependencyValidationException auditEventDependencyValidationException)
                    when (attempt < MaximumAttempts
                        && auditEventDependencyValidationException.InnerException
                            is AlreadyExistsAuditEventException)
                {
                    // Another request recorded an event first, so this one must follow that event instead.
                }
            }
        }, cancellationToken);

        private async ValueTask<AuditEvent> LinkAuditEventAsync(
            AuditEvent auditEvent,
            List<AuditEvent> existingAuditEvents)
        {
            AuditEvent previousAuditEvent =
                existingAuditEvents.MaxBy(existing => existing.SequenceNumber);

            var linkedAuditEvent = new AuditEvent
            {
                Id = Guid.NewGuid(),
                TenantId = auditEvent.TenantId,
                SigningSessionId = auditEvent.SigningSessionId,
                ParticipantId = auditEvent.ParticipantId,
                SequenceNumber = (previousAuditEvent?.SequenceNumber ?? 0) + 1,
                Type = auditEvent.Type,
                ActorId = auditEvent.ActorId,
                Detail = auditEvent.Detail,
                IpAddress = auditEvent.IpAddress,
                UserAgent = auditEvent.UserAgent,
                DocumentHash = auditEvent.DocumentHash,
                PreviousHash = previousAuditEvent?.Hash,
                CreatedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };

            linkedAuditEvent.Hash = GenerateHash(linkedAuditEvent);

            return linkedAuditEvent;
        }

        // Changing what is hashed, or its order, would break every trail already recorded.
        // Dates are hashed to the millisecond, because databases keep different precisions.
        private static string GenerateHash(AuditEvent auditEvent)
        {
            string[] values =
            [
                auditEvent.TenantId.ToString(),
                auditEvent.SigningSessionId.ToString(),
                auditEvent.ParticipantId?.ToString(),
                auditEvent.SequenceNumber.ToString(CultureInfo.InvariantCulture),
                auditEvent.Type.ToString(),
                auditEvent.ActorId,
                auditEvent.Detail,
                auditEvent.IpAddress,
                auditEvent.UserAgent,
                auditEvent.DocumentHash,
                auditEvent.PreviousHash,

                auditEvent.CreatedDate.UtcDateTime.ToString(
                    "yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture)
            ];

            return Convert.ToHexStringLower(
                SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(values)));
        }

        public ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            List<AuditEvent> auditEvents =
                await this.auditEventService.RetrieveAuditEventsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            List<AuditEvent> auditTrail =
                auditEvents.OrderBy(auditEvent => auditEvent.SequenceNumber).ToList();

            ValidateAuditTrail(auditTrail);

            return auditTrail;
        }, cancellationToken);
    }
}
