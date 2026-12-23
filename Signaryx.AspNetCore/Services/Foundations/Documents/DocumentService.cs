// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Signaryxes;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.AspNetCore.Services.Foundations.Documents
{
    internal partial class DocumentService : IDocumentService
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

        public ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate((Rule: IsInvalid(documentId), Parameter: nameof(documentId)));

            return await this.signaryxBroker.RetrieveDocumentByIdAsync(
                documentId, cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateDocumentIsNotNull(document);

            return await this.signaryxBroker.RetrieveDocumentContentAsync(
                document, cancellationToken);
        }, cancellationToken);

        public ValueTask<Document> AddSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));

            return await this.signaryxBroker.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<Document> AddProviderSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(signingSessionId)));

            return await this.signaryxBroker.CreateProviderSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);
    }
}
