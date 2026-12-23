// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Brokers.Signaryxes;

namespace Signaryx.Samples.Api.Services.Foundations.Documents
{
    public partial class DocumentService : IDocumentService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public DocumentService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentIsNotNull(document);
            ValidateContentIsNotNull(content);

            return await this.signaryxBroker.AddDocumentAsync(document, content, cancellationToken);
        }, cancellationToken);

        // Repeating this returns the signed document that is already stored.
        public ValueTask<Document> AddSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSession(tenantId, signingSessionId);

            return await this.signaryxBroker.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentIsNotNull(document);

            return await this.signaryxBroker.RetrieveDocumentContentAsync(document, cancellationToken);
        }, cancellationToken);
    }
}
