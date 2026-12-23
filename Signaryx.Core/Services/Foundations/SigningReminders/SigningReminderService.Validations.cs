// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningReminders
{
    internal partial class SigningReminderService
    {
        private static void ValidateSigningReminderIsNotNull(SigningReminder signingReminder)
        {
            if (signingReminder is null)
            {
                throw new NullSigningReminderException(
                    message: "Signing reminder is null.");
            }
        }

        private static void ValidateSigningReminder(SigningReminder signingReminder)
        {
            ValidateSigningReminderIsNotNull(signingReminder);

            Validate(
                (Rule: IsInvalid(signingReminder.TenantId),
                Parameter: nameof(SigningReminder.TenantId)),

                (Rule: IsInvalid(signingReminder.SigningSessionId),
                Parameter: nameof(SigningReminder.SigningSessionId)),

                (Rule: IsInvalid(signingReminder.ParticipantId),
                Parameter: nameof(SigningReminder.ParticipantId)),

                (Rule: IsInvalid(signingReminder.Name),
                Parameter: nameof(SigningReminder.Name)),

                (Rule: IsInvalid(signingReminder.Email),
                Parameter: nameof(SigningReminder.Email)));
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

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningReminderException =
                new InvalidSigningReminderException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningReminderException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningReminderException.ThrowIfContainsErrors();
        }
    }
}
