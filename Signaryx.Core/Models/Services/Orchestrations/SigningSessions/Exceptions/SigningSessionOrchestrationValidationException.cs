// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions
{
    internal class SigningSessionOrchestrationValidationException : Xeption
    {
        public SigningSessionOrchestrationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
