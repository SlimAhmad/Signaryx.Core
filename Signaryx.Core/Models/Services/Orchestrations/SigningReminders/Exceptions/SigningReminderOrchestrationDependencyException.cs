// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions
{
    internal class SigningReminderOrchestrationDependencyException : Xeption
    {
        public SigningReminderOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
