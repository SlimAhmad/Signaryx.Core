// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions
{
    public class InvalidSigningSessionOrchestrationException : Xeption
    {
        public InvalidSigningSessionOrchestrationException(string message)
            : base(message)
        { }
    }
}
