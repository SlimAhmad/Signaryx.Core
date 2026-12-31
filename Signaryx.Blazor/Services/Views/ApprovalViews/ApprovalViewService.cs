// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Blazor.Services.Views.ApprovalViews
{
    internal partial class ApprovalViewService : IApprovalViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly IIdentifierBroker identifierBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ApprovalViewService(
            ISignaryxBroker signaryxBroker,
            IIdentifierBroker identifierBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.identifierBroker = identifierBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<ApprovalDocumentView> RetrieveDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateApprovalView(approvalView);
            Document document = await RetrieveTenantDocumentAsync(approvalView, cancellationToken);

            return await CreateApprovalDocumentViewAsync(document, cancellationToken);
        }, cancellationToken);

        public ValueTask<ApprovalDocumentView> ApproveDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateApprovalViewOnApprove(approvalView);
            Document document = await RetrieveTenantDocumentAsync(approvalView, cancellationToken);

            var approval = new Approval
            {
                Id = await this.identifierBroker.GetIdentifierAsync(cancellationToken),
                TenantId = approvalView.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                SignatureIdentityId = approvalView.SignatureIdentityId,
                ApproverId = approvalView.ApproverId,
                CreatedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };

            Guid stampedDocumentId = await this.identifierBroker.GetIdentifierAsync(cancellationToken);

            Document approvedDocument = await this.signaryxBroker.ApproveDocumentAsync(
                approval, MapToPdfStamp(approvalView), stampedDocumentId, cancellationToken);

            return await CreateApprovalDocumentViewAsync(approvedDocument, cancellationToken);
        }, cancellationToken);

        private async ValueTask<Document> RetrieveTenantDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken)
        {
            Document document = await this.signaryxBroker.RetrieveDocumentByIdAsync(
                approvalView.DocumentId, cancellationToken);

            ValidateDocument(document, approvalView);

            return document;
        }

        private async ValueTask<ApprovalDocumentView> CreateApprovalDocumentViewAsync(
            Document document,
            CancellationToken cancellationToken)
        {
            return new ApprovalDocumentView
            {
                Id = document.Id,
                Name = document.Name,
                Version = document.Version,
                Hash = document.Hash,
                Content = await ReadContentAsync(document, cancellationToken)
            };
        }

        private async ValueTask<byte[]> ReadContentAsync(Document document, CancellationToken cancellationToken)
        {
            await using Stream content =
                await this.signaryxBroker.RetrieveDocumentContentAsync(document, cancellationToken);

            using var copy = new MemoryStream();
            await content.CopyToAsync(copy, cancellationToken);

            return copy.ToArray();
        }

        // Signaryx adds the image itself, from the saved signature.
        private static PdfStamp MapToPdfStamp(ApprovalView approvalView)
        {
            return new PdfStamp
            {
                PageNumber = approvalView.PageNumber,
                Left = approvalView.Left,
                Top = approvalView.Top,
                Width = approvalView.Width,
                Height = approvalView.Height
            };
        }
    }
}
