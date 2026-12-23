// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Services.Foundations.ProviderRequests
{
    internal interface IProviderRequestService
    {
        ValueTask<ProviderRequest> AddProviderRequestAsync(
            ProviderRequest providerRequest,
            CancellationToken cancellationToken = default);

        ValueTask<ProviderRequest> RetrieveProviderRequestByIdAsync(
            Guid providerRequestId,
            CancellationToken cancellationToken = default);

        ValueTask<ProviderRequest> ModifyProviderRequestAsync(
            ProviderRequest providerRequest,
            CancellationToken cancellationToken = default);
    }
}
