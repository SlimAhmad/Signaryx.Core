// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Services.Foundations.ProviderRequests
{
    internal partial class ProviderRequestService
    {
        private static void ValidateProviderRequestIsNotNull(ProviderRequest providerRequest)
        {
            if (providerRequest is null)
            {
                throw new NullProviderRequestException(
                    message: "Provider request is null.");
            }
        }
    }
}
