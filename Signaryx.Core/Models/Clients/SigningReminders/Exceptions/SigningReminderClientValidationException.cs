// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningReminders.Exceptions
{
    public class SigningReminderClientValidationException : Xeption
    {
        public SigningReminderClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
