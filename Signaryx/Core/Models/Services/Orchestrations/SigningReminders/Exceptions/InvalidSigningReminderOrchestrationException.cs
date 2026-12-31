// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions
{
    public class InvalidSigningReminderOrchestrationException : Xeption
    {
        public InvalidSigningReminderOrchestrationException(string message)
            : base(message)
        { }
    }
}
