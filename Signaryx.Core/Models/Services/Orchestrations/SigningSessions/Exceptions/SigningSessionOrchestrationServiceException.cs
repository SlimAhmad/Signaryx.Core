// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions
{
    internal class SigningSessionOrchestrationServiceException : Xeption
    {
        public SigningSessionOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
