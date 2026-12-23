// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningReminders.Exceptions
{
    public class SigningReminderClientServiceException : Xeption
    {
        public SigningReminderClientServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
