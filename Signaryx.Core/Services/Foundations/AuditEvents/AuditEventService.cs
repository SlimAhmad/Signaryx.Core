// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Services.Foundations.AuditEvents
{
    internal partial class AuditEventService : IAuditEventService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public AuditEventService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<AuditEvent> AddAuditEventAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateAuditEventOnAddAsync(auditEvent);

            return await this.storageBroker.InsertAuditEventAsync(
                auditEvent, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<AuditEvent>> RetrieveAuditEventsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            return await this.storageBroker.SelectAuditEventsBySigningSessionIdAsync(
                signingSessionId, cancellationToken);
        }, cancellationToken);
    }
}
