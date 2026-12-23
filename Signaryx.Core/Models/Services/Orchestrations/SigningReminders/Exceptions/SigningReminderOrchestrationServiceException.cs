// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions
{
    internal class SigningReminderOrchestrationServiceException : Xeption
    {
        public SigningReminderOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
