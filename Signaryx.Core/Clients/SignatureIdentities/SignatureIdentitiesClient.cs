// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Processings.SignatureIdentities;

namespace Signaryx.Core.Clients.SignatureIdentities
{
    internal partial class SignatureIdentitiesClient : ISignatureIdentitiesClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SignatureIdentitiesClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.AddSignatureIdentityAsync(signatureIdentity, cancellationToken), cancellationToken);
        }

        public async ValueTask<SignatureIdentity> RevokeSignatureIdentityAsync(
            Guid tenantId,
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RevokeSignatureIdentityAsync(
                    tenantId, signatureIdentityId, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<ISignatureIdentityProcessingService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ISignatureIdentityProcessingService signatureIdentityProcessingService =
                    serviceScope.ServiceProvider.GetRequiredService<ISignatureIdentityProcessingService>();

                return await operation(signatureIdentityProcessingService);
            }, cancellationToken);
        }
    }
}
