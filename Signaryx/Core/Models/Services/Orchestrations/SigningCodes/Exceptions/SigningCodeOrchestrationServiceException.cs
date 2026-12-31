// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions
{
    internal class SigningCodeOrchestrationServiceException : Xeption
    {
        public SigningCodeOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
