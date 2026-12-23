// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Services.Coordinations.SigningCompletions;

namespace Signaryx.Core.Clients.SignedDocuments
{
    internal partial class SignedDocumentsClient : ISignedDocumentsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SignedDocumentsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.CreateSignedDocumentAsync(tenantId, signingSessionId, cancellationToken), cancellationToken);
        }

        public async ValueTask<List<PdfSignature>> CheckDocumentSignaturesAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.CheckDocumentSignaturesAsync(tenantId, documentId, cancellationToken), cancellationToken);
        }

        public async ValueTask<Document> RenewSignedDocumentAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RenewSignedDocumentAsync(tenantId, documentId, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<ISigningCompletionCoordinationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ISigningCompletionCoordinationService signingCompletionCoordinationService =
                    serviceScope.ServiceProvider.GetRequiredService<ISigningCompletionCoordinationService>();

                return await operation(signingCompletionCoordinationService);
            }, cancellationToken);
        }
    }
}
