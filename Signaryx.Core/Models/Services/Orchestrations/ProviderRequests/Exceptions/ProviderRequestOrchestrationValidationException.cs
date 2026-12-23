// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions
{
    internal class ProviderRequestOrchestrationValidationException : Xeption
    {
        public ProviderRequestOrchestrationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
