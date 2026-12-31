// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions
{
    public class InvalidSigningCodeOrchestrationException : Xeption
    {
        public InvalidSigningCodeOrchestrationException(string message)
            : base(message)
        { }
    }
}
