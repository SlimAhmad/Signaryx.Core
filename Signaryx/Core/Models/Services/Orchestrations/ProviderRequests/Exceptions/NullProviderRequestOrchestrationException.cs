// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions
{
    public class NullProviderRequestOrchestrationException : Xeption
    {
        public NullProviderRequestOrchestrationException(string message)
            : base(message)
        { }
    }
}
