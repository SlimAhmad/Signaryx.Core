// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<ProviderRequest> ProviderRequests { get; set; }

        public async ValueTask<ProviderRequest> InsertProviderRequestAsync(
            ProviderRequest providerRequest,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(providerRequest, cancellationToken);

        public async ValueTask<ProviderRequest> SelectProviderRequestByIdAsync(
            Guid providerRequestId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<ProviderRequest>(
                providerRequest => providerRequest.Id == providerRequestId, cancellationToken);

        public async ValueTask<ProviderRequest> UpdateProviderRequestAsync(
            ProviderRequest providerRequest,
            ProviderRequest storageProviderRequest,
            CancellationToken cancellationToken = default) =>
            await UpdateAsync(providerRequest, storageProviderRequest, cancellationToken);
    }
}
