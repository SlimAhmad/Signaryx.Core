// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Services.Foundations.Documents
{
    internal partial class DocumentService : IDocumentService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public DocumentService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> AddDocumentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateDocumentOnAddAsync(document);

            return await this.storageBroker.InsertDocumentAsync(
                document, cancellationToken);
        }, cancellationToken);

        public ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentId(documentId);

            Document maybeDocument =
                await this.storageBroker.SelectDocumentByIdAsync(
                    documentId, cancellationToken);

            ValidateDocumentIsFound(maybeDocument, documentId);

            return maybeDocument;
        }, cancellationToken);

        public ValueTask<List<Document>> RetrieveDocumentsByOriginalDocumentIdAsync(
            Guid originalDocumentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOriginalDocumentId(originalDocumentId);

            return await this.storageBroker.SelectDocumentsByOriginalDocumentIdAsync(
                originalDocumentId, cancellationToken);
        }, cancellationToken);
    }
}
