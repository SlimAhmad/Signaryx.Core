// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SigningReminders
{
    internal partial class SigningReminderOrchestrationService
    {
        private static void ValidateIds(Guid tenantId, Guid signingSessionId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(SigningReminder.TenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(SigningReminder.SigningSessionId)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void ValidateTenant(Guid tenantId, SigningSession signingSession) =>
            Validate(
                (Rule: IsOtherTenant(tenantId, signingSession.TenantId), Parameter: nameof(SigningSession.TenantId)));

        private static dynamic IsOtherTenant(Guid tenantId, Guid sessionTenantId) => new
        {
            Condition = tenantId != sessionTenantId,
            Message = "Does not match the signing session"
        };

        private static void ValidateIsOpen(SigningSession signingSession, DateTimeOffset currentDate)
        {
            Validate(
                (Rule: IsNotInProgress(signingSession.Status),
                Parameter: nameof(SigningSession.Status)),

                (Rule: IsExpired(signingSession.ExpirationDate, currentDate),
                Parameter: nameof(SigningSession.ExpirationDate)),

                (Rule: IsHandledByProvider(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)));
        }

        private static dynamic IsNotInProgress(SigningSessionStatus status) => new
        {
            Condition = status != SigningSessionStatus.InProgress,
            Message = $"Signing session is {status}"
        };

        // Only the provider knows where this person signs.
        private static dynamic IsHandledByProvider(string providerName) => new
        {
            Condition = providerName is not null,
            Message = $"Signing session is handled by {providerName}"
        };

        private static dynamic IsExpired(DateTimeOffset? expirationDate, DateTimeOffset currentDate) => new
        {
            Condition = expirationDate <= currentDate,
            Message = "Signing session is expired"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningReminderOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningReminderOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
