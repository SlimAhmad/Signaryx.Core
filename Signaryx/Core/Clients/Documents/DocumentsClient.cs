// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Services.Orchestrations.Documents;

namespace Signaryx.Core.Clients.Documents
{
    internal partial class DocumentsClient : IDocumentsClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public DocumentsClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.AddDocumentAsync(document, content, cancellationToken), cancellationToken);
        }

        public async ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveDocumentByIdAsync(documentId, cancellationToken), cancellationToken);
        }

        public async ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteAsync(service =>
                service.RetrieveDocumentContentAsync(document, cancellationToken), cancellationToken);
        }

        // Every call gets its own services and database context, so one client can serve many requests at once.
        private async ValueTask<T> ExecuteAsync<T>(
            Func<IDocumentOrchestrationService, ValueTask<T>> operation,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IDocumentOrchestrationService documentOrchestrationService =
                    serviceScope.ServiceProvider.GetRequiredService<IDocumentOrchestrationService>();

                return await operation(documentOrchestrationService);
            }, cancellationToken);
        }
    }
}
