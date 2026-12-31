// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Coordinations.ProviderSignings;

namespace Signaryx.Core.Clients.ProviderSignings
{
    internal partial class ProviderSigningsClient : IProviderSigningsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public ProviderSigningsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<SigningSession> SendSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.SendSigningSessionAsync(signingAction, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> RefreshSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RefreshSigningSessionAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.ProcessSigningWebhookAsync(tenantId, signingWebhook, cancellationToken), cancellationToken);
        }

        public async ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.CancelSigningSessionAsync(signingAction, cancellationToken), cancellationToken);
        }

        public async ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.CreateSignedDocumentAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        public async ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveSigningPageAsync(
                    tenantId, signingSessionId, participantId, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<IProviderSigningCoordinationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IProviderSigningCoordinationService providerSigningCoordinationService =
                    serviceScope.ServiceProvider.GetRequiredService<IProviderSigningCoordinationService>();

                return await operation(providerSigningCoordinationService);
            }, cancellationToken);
        }
    }
}
