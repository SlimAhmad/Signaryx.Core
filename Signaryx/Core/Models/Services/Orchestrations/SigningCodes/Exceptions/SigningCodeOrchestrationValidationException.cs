// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions
{
    internal class SigningCodeOrchestrationValidationException : Xeption
    {
        public SigningCodeOrchestrationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
