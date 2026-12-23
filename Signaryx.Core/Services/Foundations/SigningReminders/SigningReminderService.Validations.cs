// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
