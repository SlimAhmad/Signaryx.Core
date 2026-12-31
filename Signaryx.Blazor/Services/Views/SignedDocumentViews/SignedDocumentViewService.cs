// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.SignedDocumentViews
{
    internal partial class SignedDocumentViewService : ISignedDocumentViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignedDocumentViewService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SignedDocumentView> CreateSignedDocumentViewAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateIds(tenantId, signingSessionId);

            SigningSession signingSession = await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);

            ValidateIsCompleted(signingSession);

            Document signedDocument = signingSession.ProviderName is null
                ? await this.signaryxBroker.CreateSignedDocumentAsync(
                    tenantId, signingSessionId, cancellationToken)
                : await this.signaryxBroker.CreateProviderSignedDocumentAsync(
                    tenantId, signingSessionId, cancellationToken);

            List<PdfSignature> pdfSignatures =
                await this.signaryxBroker.CheckDocumentSignaturesAsync(
                    tenantId, signedDocument.Id, cancellationToken);

            return new SignedDocumentView
            {
                Id = signedDocument.Id,
                Name = signedDocument.Name,
                Version = signedDocument.Version,
                Hash = signedDocument.Hash,
                Content = await ReadContentAsync(signedDocument, cancellationToken),
                Signatures = pdfSignatures
            };
        }, cancellationToken);

        private async ValueTask<byte[]> ReadContentAsync(Document document, CancellationToken cancellationToken)
        {
            await using Stream content =
                await this.signaryxBroker.RetrieveDocumentContentAsync(document, cancellationToken);

            using var copy = new MemoryStream();
            await content.CopyToAsync(copy, cancellationToken);

            return copy.ToArray();
        }
    }
}
