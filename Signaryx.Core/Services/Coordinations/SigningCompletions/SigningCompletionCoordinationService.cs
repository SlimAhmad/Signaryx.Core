// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.SignatureFields;
using Signaryx.Core.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningCompletions
{
    internal partial class SigningCompletionCoordinationService : ISigningCompletionCoordinationService
    {
        private readonly IDocumentOrchestrationService documentOrchestrationService;
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;
        private readonly ISignatureFieldOrchestrationService signatureFieldOrchestrationService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningCompletionCoordinationService(
            IDocumentOrchestrationService documentOrchestrationService,
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            ISignatureFieldOrchestrationService signatureFieldOrchestrationService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.documentOrchestrationService = documentOrchestrationService;
            this.signingSessionOrchestrationService = signingSessionOrchestrationService;
            this.signatureFieldOrchestrationService = signatureFieldOrchestrationService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    tenantId, signingSessionId, cancellationToken);

            ValidateIsCompleted(signingSession);

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            List<SignatureField> signatureFields =
                await this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    tenantId, signingSessionId, cancellationToken);

            bool canSealPdfs =
                await this.signatureFieldOrchestrationService.CanSealPdfsAsync(cancellationToken);

            List<Document> documentVersions =
                await this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    document.OriginalDocumentId, cancellationToken);

            // A repeated request finds the signed document. Its id is no proof, because applications choose ids too.
            Document signedDocument =
                FindNewestSignedDocument(documentVersions, signingSession.Id);

            if (signedDocument is not null)
            {
                return signedDocument;
            }

            if (signatureFields.Count == 0 && (canSealPdfs is false || IsPdf(document) is false))
            {
                return document;
            }

            ValidateSignatureFieldsAreSigned(signatureFields);

            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    document, cancellationToken);

            await using Stream signedContent =
                await CreateSignedContentAsync(content, signatureFields, canSealPdfs, cancellationToken);

            Document newDocument =
                await CreateNextVersionAsync(
                    document, documentVersions, id: signingSession.Id, signingSessionId: signingSession.Id);

            return await this.documentOrchestrationService.AddDocumentAsync(
                newDocument, signedContent, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<PdfSignature>> CheckDocumentSignaturesAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(documentId, cancellationToken);

            ValidateTenant(document, tenantId);

            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(document, cancellationToken);

            return await this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(content, cancellationToken);
        }, cancellationToken);

        public ValueTask<Document> RenewSignedDocumentAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(documentId, cancellationToken);

            ValidateTenant(document, tenantId);
            ValidateIsSigned(document);

            List<Document> documentVersions =
                await this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    document.OriginalDocumentId, cancellationToken);

            Document newestDocument =
                FindNewestSignedDocument(documentVersions, document.SigningSessionId.Value);

            // A repeated request finds the renewed document, instead of renewing the old one again.
            if (newestDocument.Version > document.Version)
            {
                return newestDocument;
            }

            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(document, cancellationToken);

            await using Stream renewedContent =
                await this.signatureFieldOrchestrationService.RenewPdfSealAsync(content, cancellationToken);

            Document newDocument =
                await CreateNextVersionAsync(
                    document,
                    documentVersions,
                    id: Guid.NewGuid(),
                    signingSessionId: document.SigningSessionId.Value);

            return await this.documentOrchestrationService.AddDocumentAsync(
                newDocument, renewedContent, cancellationToken);
        }, cancellationToken);

        // Renewing the seal of a signed document adds another version for the same session.
        private static Document FindNewestSignedDocument(List<Document> documentVersions, Guid signingSessionId)
        {
            return documentVersions
                .Where(documentVersion => documentVersion.SigningSessionId == signingSessionId)
                    .MaxBy(documentVersion => documentVersion.Version);
        }

        private async ValueTask<Document> CreateNextVersionAsync(
            Document document,
            List<Document> documentVersions,
            Guid id,
            Guid signingSessionId)
        {
            return new Document
            {
                Id = id,
                TenantId = document.TenantId,
                OriginalDocumentId = document.OriginalDocumentId,
                Version = documentVersions.Max(documentVersion => documentVersion.Version) + 1,
                Name = document.Name,
                ContentType = document.ContentType,
                SigningSessionId = signingSessionId,
                CreatedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };
        }

        // The seal comes last, because any later change to the file would break it.
        private async ValueTask<Stream> CreateSignedContentAsync(
            Stream content,
            List<SignatureField> signatureFields,
            bool canSealPdfs,
            CancellationToken cancellationToken)
        {
            if (signatureFields.Count == 0)
            {
                return await this.signatureFieldOrchestrationService.SealPdfAsync(content, cancellationToken);
            }

            Stream stampedContent =
                await this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    content, signatureFields, cancellationToken);

            if (canSealPdfs is false)
            {
                return stampedContent;
            }

            await using (stampedContent)
            {
                return await this.signatureFieldOrchestrationService.SealPdfAsync(
                    stampedContent, cancellationToken);
            }
        }

        private static bool IsPdf(Document document) =>
            string.Equals(document.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase);
    }
}
