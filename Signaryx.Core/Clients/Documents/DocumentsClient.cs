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
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public async ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public async ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
