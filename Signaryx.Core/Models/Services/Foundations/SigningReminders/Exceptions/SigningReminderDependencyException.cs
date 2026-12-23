// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions
{
    internal class SigningReminderDependencyException : Xeption
    {
        public SigningReminderDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
