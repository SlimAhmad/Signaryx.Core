// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Files;
using Signaryx.Core.Services.Foundations.Hashes;

namespace Signaryx.Core.Services.Orchestrations.Documents
{
    internal partial class DocumentOrchestrationService : IDocumentOrchestrationService
    {
        private readonly IHashService hashService;
        private readonly IFileService fileService;
        private readonly IDocumentService documentService;
        private readonly ILoggingBroker loggingBroker;

        public DocumentOrchestrationService(
            IHashService hashService,
            IFileService fileService,
            IDocumentService documentService,
            ILoggingBroker loggingBroker)
        {
            this.hashService = hashService;
            this.fileService = fileService;
            this.documentService = documentService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentOnAdd(document, content);

            if (document.OriginalDocumentId != document.Id)
            {
                List<Document> documentVersions =
                    await this.documentService.RetrieveDocumentsByOriginalDocumentIdAsync(
                        document.OriginalDocumentId, cancellationToken);

                ValidateOriginalDocumentIsFound(document, documentVersions);
                ValidateVersionIsNext(document, documentVersions);
            }

            return await StoreDocumentAsync(document, content, cancellationToken);
        }, cancellationToken);

        private async ValueTask<Document> StoreDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken)
        {
            string hash =
                await this.hashService.GenerateHashAsync(content, cancellationToken);

            content.Position = 0;

            document.FileReference =
                await this.fileService.AddFileAsync(
                    filePath: $"{document.TenantId}/{document.Id}/{hash}",
                    content,
                    cancellationToken);

            document.Hash = hash;
            document.Size = content.Length;

            return await this.documentService.AddDocumentAsync(
                document, cancellationToken);
        }

        public ValueTask<Document> EnsureDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentOnAdd(document, content);

            // A repeated request can bring a stream that the first attempt already read.
            content.Position = 0;

            List<Document> documentVersions =
                await this.documentService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    document.Id, cancellationToken);

            Document existingDocument =
                documentVersions.Find(documentVersion => documentVersion.Id == document.Id);

            if (existingDocument is null)
            {
                return await StoreDocumentAsync(document, content, cancellationToken);
            }

            string hash =
                await this.hashService.GenerateHashAsync(content, cancellationToken);

            ValidateAgainstExistingDocument(document, hash, existingDocument);

            return existingDocument;
        }, cancellationToken);

        public ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentId(documentId);

            return await this.documentService.RetrieveDocumentByIdAsync(
                documentId, cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentIsNotNull(document);

            Stream content =
                await this.fileService.RetrieveFileAsync(
                    document.FileReference, cancellationToken);

            try
            {
                string hash =
                    await this.hashService.GenerateHashAsync(content, cancellationToken);

                ValidateContentIsUnchanged(document, hash);
                content.Position = 0;

                return content;
            }
            catch
            {
                await content.DisposeAsync();

                throw;
            }
        }, cancellationToken);

        public ValueTask<List<Document>> RetrieveDocumentsByOriginalDocumentIdAsync(
            Guid originalDocumentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOriginalDocumentId(originalDocumentId);

            return await this.documentService.RetrieveDocumentsByOriginalDocumentIdAsync(
                originalDocumentId, cancellationToken);
        }, cancellationToken);
    }
}
