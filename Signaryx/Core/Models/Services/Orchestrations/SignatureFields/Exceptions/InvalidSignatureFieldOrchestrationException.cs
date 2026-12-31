// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions
{
    public class InvalidSignatureFieldOrchestrationException : Xeption
    {
        public InvalidSignatureFieldOrchestrationException(string message)
            : base(message)
        { }
    }
}
