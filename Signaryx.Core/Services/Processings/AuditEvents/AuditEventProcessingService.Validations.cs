// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;

namespace Signaryx.Core.Services.Processings.AuditEvents
{
    internal partial class AuditEventProcessingService
    {
        private static void ValidateAuditEventIsNotNull(AuditEvent auditEvent)
        {
            if (auditEvent is null)
            {
                throw new NullAuditEventProcessingException(
                    message: "Audit event is null.");
            }
        }

        private static void ValidateSigningSessionId(Guid signingSessionId) =>
            Validate((Rule: IsInvalid(signingSessionId), Parameter: nameof(AuditEvent.SigningSessionId)));

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void ValidateAuditTrail(List<AuditEvent> auditTrail)
        {
            AuditEvent previousAuditEvent = null;

            for (int index = 0; index < auditTrail.Count; index++)
            {
                AuditEvent auditEvent = auditTrail[index];

                Validate(
                    (Rule: IsBroken(auditEvent, previousAuditEvent, position: index + 1),
                    Parameter: nameof(AuditEvent.Hash)));

                previousAuditEvent = auditEvent;
            }
        }

        private static dynamic IsBroken(
            AuditEvent auditEvent,
            AuditEvent previousAuditEvent,
            int position) => new
        {
            Condition = auditEvent.SequenceNumber != position
                || auditEvent.PreviousHash != previousAuditEvent?.Hash
                || auditEvent.Hash != GenerateHash(auditEvent),

            Message = $"Event {position} does not match what was recorded"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidAuditEventProcessingException =
                new InvalidAuditEventProcessingException(
                    message: "Audit event is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidAuditEventProcessingException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidAuditEventProcessingException.ThrowIfContainsErrors();
        }
    }
}
