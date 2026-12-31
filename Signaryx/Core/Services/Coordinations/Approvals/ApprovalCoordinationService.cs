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
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.Stampings;

namespace Signaryx.Core.Services.Coordinations.Approvals
{
    internal partial class ApprovalCoordinationService : IApprovalCoordinationService
    {
        private readonly IDocumentOrchestrationService documentOrchestrationService;
        private readonly IStampingOrchestrationService stampingOrchestrationService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ApprovalCoordinationService(
            IDocumentOrchestrationService documentOrchestrationService,
            IStampingOrchestrationService stampingOrchestrationService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.documentOrchestrationService = documentOrchestrationService;
            this.stampingOrchestrationService = stampingOrchestrationService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> ApproveDocumentAsync(
            Approval approval,
            PdfStamp stamp,
            Guid stampedDocumentId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(approval, name: "Approval");
            ValidateIsNotNull(stamp, name: "PDF stamp");
            ValidateStampedDocumentId(stampedDocumentId);

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    approval.DocumentId, cancellationToken);

            ValidateApprovedDocument(document, approval);

            List<Document> documentVersions =
                await this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    document.OriginalDocumentId, cancellationToken);

            Document existingStampedDocument =
                FindStampedDocument(document, stampedDocumentId, documentVersions);

            // A repeated request gets the version that the first one stored, so nothing is stamped twice.
            if (existingStampedDocument is not null)
            {
                await this.stampingOrchestrationService.VerifyApprovalAsync(
                    approval, cancellationToken);

                return existingStampedDocument;
            }

            ValidateIsLatestVersion(document, documentVersions);

            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    document, cancellationToken);

            await using Stream stampedContent =
                await this.stampingOrchestrationService.StampApprovedPdfAsync(
                    approval, content, stamp, cancellationToken);

            Document stampedDocument =
                await CreateNextVersionAsync(document, stampedDocumentId);

            return await this.documentOrchestrationService.AddDocumentAsync(
                stampedDocument, stampedContent, cancellationToken);
        }, cancellationToken);

        private static Document FindStampedDocument(
            Document document,
            Guid stampedDocumentId,
            List<Document> documentVersions)
        {
            return documentVersions.Find(documentVersion =>
                documentVersion.Id == stampedDocumentId
                    && documentVersion.Version == document.Version + 1
                    && documentVersion.SigningSessionId is null);
        }

        private async ValueTask<Document> CreateNextVersionAsync(Document document, Guid nextDocumentId)
        {
            return new Document
            {
                Id = nextDocumentId,
                TenantId = document.TenantId,
                OriginalDocumentId = document.OriginalDocumentId,
                Version = document.Version + 1,
                Name = document.Name,
                ContentType = document.ContentType,
                CreatedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };
        }
    }
}
