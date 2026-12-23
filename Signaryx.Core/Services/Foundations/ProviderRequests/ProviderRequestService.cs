// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Services.Foundations.ProviderRequests
{
    internal partial class ProviderRequestService : IProviderRequestService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ProviderRequestService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<ProviderRequest> AddProviderRequestAsync(
            ProviderRequest providerRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateProviderRequestOnAddAsync(providerRequest);

            return await this.storageBroker.InsertProviderRequestAsync(
                providerRequest, cancellationToken);
        }, cancellationToken);

        public ValueTask<ProviderRequest> RetrieveProviderRequestByIdAsync(
            Guid providerRequestId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateProviderRequestId(providerRequestId);

            ProviderRequest maybeProviderRequest =
                await this.storageBroker.SelectProviderRequestByIdAsync(
                    providerRequestId, cancellationToken);

            ValidateProviderRequestIsFound(maybeProviderRequest, providerRequestId);

            return maybeProviderRequest;
        }, cancellationToken);

        public ValueTask<ProviderRequest> ModifyProviderRequestAsync(
            ProviderRequest providerRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateProviderRequestOnModifyAsync(providerRequest);

            ProviderRequest maybeProviderRequest =
                await this.storageBroker.SelectProviderRequestByIdAsync(
                    providerRequest.Id, cancellationToken);

            ValidateProviderRequestIsFound(maybeProviderRequest, providerRequest.Id);
            ValidateAgainstStorageProviderRequest(providerRequest, maybeProviderRequest);

            return await this.storageBroker.UpdateProviderRequestAsync(
                providerRequest, maybeProviderRequest, cancellationToken);
        }, cancellationToken);
    }
}
