// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionOrchestrationException(
                    message: "Signing session is null.");
            }
        }

        private static void ValidateParticipantsAreNotNull(List<Participant> participants)
        {
            if (participants is null || participants.Contains(item: null))
            {
                throw new NullSigningSessionOrchestrationException(
                    message: "Participants are null.");
            }
        }

        private static void ValidateParticipants(SigningSession signingSession, List<Participant> participants)
        {
            Validate(
                (Rule: IsEmpty(participants), Parameter: nameof(participants)),
                (Rule: IsOtherTenant(participants, signingSession.TenantId), Parameter: nameof(participants)));
        }

        private static dynamic IsEmpty(List<Participant> participants) => new
        {
            Condition = participants.Count == 0,
            Message = "At least one is required"
        };

        private static dynamic IsOtherTenant(List<Participant> participants, Guid tenantId) => new
        {
            Condition = participants.Any(participant => participant.TenantId != tenantId),
            Message = "Must belong to the same tenant"
        };

        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningSessionOrchestrationException(
                    message: "Signing action is null.");
            }
        }

        private static void ValidateSigningAction(SigningAction signingAction)
        {
            ValidateSigningActionIsNotNull(signingAction);

            Validate(
                (Rule: IsInvalid(signingAction.TenantId),
                Parameter: nameof(SigningAction.TenantId)),

                (Rule: IsInvalid(signingAction.SigningSessionId),
                Parameter: nameof(SigningAction.SigningSessionId)),

                (Rule: IsInvalid(signingAction.ActorId),
                Parameter: nameof(SigningAction.ActorId)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static void ValidateTenant(Guid tenantId, SigningSession signingSession)
        {
            Validate(
                (Rule: IsOtherTenant(tenantId, signingSession.TenantId),
                Parameter: nameof(SigningAction.TenantId)));
        }

        private static dynamic IsOtherTenant(Guid tenantId, Guid sessionTenantId) => new
        {
            Condition = tenantId != sessionTenantId,
            Message = "Does not match the signing session"
        };

        // Nobody can sign in Signaryx while a provider collects the signatures.
        private static void ValidateProvider(string providerName, SigningSession signingSession)
        {
            Validate(
                (Rule: IsOtherProvider(providerName, signingSession.ProviderName),
                Parameter: nameof(SigningAction.ProviderName)));
        }

        private static dynamic IsOtherProvider(string providerName, string sessionProviderName) => new
        {
            Condition = providerName != sessionProviderName,
            Message = $"Signing session is handled by {sessionProviderName ?? "Signaryx"}"
        };

        private static void ValidateCreationIsComplete(List<AuditEvent> auditTrail) =>
            Validate((Rule: IsNotComplete(auditTrail), Parameter: nameof(SigningSession.Status)));

        private static dynamic IsNotComplete(List<AuditEvent> auditTrail) => new
        {
            Condition = IsCreationComplete(auditTrail) is false,
            Message = "Creation did not finish, create the session again"
        };

        private async ValueTask ValidateIsNotExpiredAsync(SigningSession signingSession)
        {
            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            Validate(
                (Rule: IsExpired(signingSession.ExpirationDate, currentDate),
                Parameter: nameof(SigningSession.ExpirationDate)));
        }

        // A provider closes its own requests on time, so an answer it reports later was still given in time.
        private async ValueTask ValidateCanAnswerAsync(SigningSession signingSession)
        {
            if (signingSession.ProviderName is null)
            {
                await ValidateIsNotExpiredAsync(signingSession);
            }
        }

        private static dynamic IsExpired(DateTimeOffset? expirationDate, DateTimeOffset currentDate) => new
        {
            Condition = expirationDate <= currentDate,
            Message = "Signing session is expired"
        };

        private static void ValidateSigningActionWithParticipant(SigningAction signingAction)
        {
            ValidateSigningActionIsNotNull(signingAction);

            Validate(
                (Rule: IsInvalid(signingAction.TenantId),
                Parameter: nameof(SigningAction.TenantId)),

                (Rule: IsInvalid(signingAction.SigningSessionId),
                Parameter: nameof(SigningAction.SigningSessionId)),

                (Rule: IsInvalid(signingAction.ParticipantId.GetValueOrDefault()),
                Parameter: nameof(SigningAction.ParticipantId)),

                (Rule: IsInvalid(signingAction.ActorId),
                Parameter: nameof(SigningAction.ActorId)));
        }

        // An action that stopped halfway can be repeated, so the status it leads to is accepted too.
        private static void ValidateIsInProgress(SigningSession signingSession, SigningSessionStatus finalStatus)
        {
            Validate(
                (Rule: IsNotInProgress(signingSession.Status, finalStatus),
                Parameter: nameof(SigningSession.Status)));
        }

        private static dynamic IsNotInProgress(
            SigningSessionStatus status,
            SigningSessionStatus finalStatus) => new
        {
            Condition = status != SigningSessionStatus.InProgress && status != finalStatus,
            Message = $"Signing session is {status}"
        };

        private static void ValidateIds(Guid tenantId, Guid signingSessionId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(SigningAction.TenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(SigningAction.SigningSessionId)));
        }

        private static void ValidateTenantId(Guid tenantId) =>
            Validate((Rule: IsInvalid(tenantId), Parameter: nameof(SigningAction.TenantId)));

        private async ValueTask ValidateIsPastExpirationAsync(SigningSession signingSession)
        {
            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            Validate(
                (Rule: IsNotExpired(signingSession.ExpirationDate, currentDate),
                Parameter: nameof(SigningSession.ExpirationDate)));
        }

        private static dynamic IsNotExpired(DateTimeOffset? expirationDate, DateTimeOffset currentDate) => new
        {
            Condition = expirationDate is null || expirationDate > currentDate,
            Message = "Signing session is not expired yet"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningSessionOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningSessionOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
