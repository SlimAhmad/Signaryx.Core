// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Abstractions.SigningReminders;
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
