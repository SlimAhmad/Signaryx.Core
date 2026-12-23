// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions
{
    internal class ProviderRequestOrchestrationServiceException : Xeption
    {
        public ProviderRequestOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
