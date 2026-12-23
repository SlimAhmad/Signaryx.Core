// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.ProviderRequests
{
    internal partial class ProviderRequestOrchestrationService
    {
        private static void ValidateSigningRequestIsNotNull(SigningRequest signingRequest)
        {
            if (signingRequest is null)
            {
                throw new NullProviderRequestOrchestrationException(
                    message: "Signing request is null.");
            }
        }
    }
}
