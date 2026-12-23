// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions
{
    internal class SigningReminderValidationException : Xeption
    {
        public SigningReminderValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
