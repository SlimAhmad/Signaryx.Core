// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<ProviderRequest> InsertProviderRequestAsync(
            ProviderRequest providerRequest,
            CancellationToken cancellationToken = default);

        ValueTask<ProviderRequest> SelectProviderRequestByIdAsync(
            Guid providerRequestId,
            CancellationToken cancellationToken = default);

        ValueTask<ProviderRequest> UpdateProviderRequestAsync(
            ProviderRequest providerRequest,
            ProviderRequest storageProviderRequest,
            CancellationToken cancellationToken = default);
    }
}
