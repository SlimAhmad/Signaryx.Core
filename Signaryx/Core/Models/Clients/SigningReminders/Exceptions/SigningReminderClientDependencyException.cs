// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningReminders.Exceptions
{
    public class SigningReminderClientDependencyException : Xeption
    {
        public SigningReminderClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
