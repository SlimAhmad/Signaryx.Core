// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions
{
    public class NullSigningSessionOrchestrationException : Xeption
    {
        public NullSigningSessionOrchestrationException(string message)
            : base(message)
        { }
    }
}
