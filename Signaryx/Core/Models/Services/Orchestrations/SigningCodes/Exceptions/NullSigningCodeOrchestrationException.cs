// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions
{
    public class NullSigningCodeOrchestrationException : Xeption
    {
        public NullSigningCodeOrchestrationException(string message)
            : base(message)
        { }
    }
}
