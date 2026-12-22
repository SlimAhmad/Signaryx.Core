// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;

namespace Signaryx.Core.Services.Foundations.AuditEvents
{
    internal partial class AuditEventService
    {
        private static void ValidateAuditEventOnAdd(AuditEvent auditEvent)
        {
            ValidateAuditEventIsNotNull(auditEvent);

            Validate(
                (Rule: IsInvalid(auditEvent.Id), Parameter: nameof(AuditEvent.Id)),
                (Rule: IsInvalid(auditEvent.TenantId), Parameter: nameof(AuditEvent.TenantId)),
                (Rule: IsInvalid(auditEvent.SigningSessionId),
                Parameter: nameof(AuditEvent.SigningSessionId)),
                (Rule: IsInvalid(auditEvent.SequenceNumber),
                Parameter: nameof(AuditEvent.SequenceNumber)),
                (Rule: IsInvalid(auditEvent.ActorId), Parameter: nameof(AuditEvent.ActorId)),
                (Rule: IsInvalidHash(auditEvent.DocumentHash),
                Parameter: nameof(AuditEvent.DocumentHash)),
                (Rule: IsInvalidHash(auditEvent.Hash), Parameter: nameof(AuditEvent.Hash)),
                (Rule: IsInvalid(auditEvent.CreatedDate),
                Parameter: nameof(AuditEvent.CreatedDate)));
        }

        private static void ValidateAuditEventIsNotNull(AuditEvent auditEvent)
        {
            if (auditEvent is null)
            {
                throw new NullAuditEventException(
                    message: "Audit event is null.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(int sequenceNumber) => new
        {
            Condition = sequenceNumber < 1,
            Message = "Must be 1 or higher"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Required"
        };

        private static dynamic IsInvalidHash(string hash) => new
        {
            Condition = IsSha256Hash(hash) is false,
            Message = "Must be a lowercase SHA-256 hash"
        };

        private static bool IsSha256Hash(string hash) =>
            hash is { Length: 64 } && hash.All(Char.IsAsciiHexDigitLower);

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidAuditEventException =
                new InvalidAuditEventException(
                    message: "Audit event is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidAuditEventException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidAuditEventException.ThrowIfContainsErrors();
        }
    }
}
