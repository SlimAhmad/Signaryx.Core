// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Samples.Blazor.Brokers.DateTimes;
using Signaryx.Samples.Blazor.Brokers.Identifiers;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;

namespace Signaryx.Samples.Blazor.Services.Views.ApprovalViews
{
    public partial class ApprovalViewService : IApprovalViewService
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

        public ValueTask<ApprovedDocumentView> ApproveDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateApprovalView(approvalView);
            DateTimeOffset now = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            Document document = await AddDocumentAsync(approvalView, now, cancellationToken);

            SignatureIdentity signatureIdentity =
                await AddSignatureIdentityAsync(approvalView, now, cancellationToken);

            var approval = new Approval
            {
                Id = await this.identifierBroker.GetIdentifierAsync(),
                TenantId = SampleTenant.Id,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                SignatureIdentityId = signatureIdentity.Id,
                ApproverId = approvalView.ApproverId,
                CreatedDate = now
            };

            Guid stampedDocumentId = await this.identifierBroker.GetIdentifierAsync();

            Document approvedDocument = await this.signaryxBroker.ApproveDocumentAsync(
                approval, MapToPdfStamp(approvalView), stampedDocumentId, cancellationToken);

            return new ApprovedDocumentView
            {
                Name = approvedDocument.Name,
                Version = approvedDocument.Version,
                Hash = approvedDocument.Hash,
                Content = await ReadContentAsync(approvedDocument, cancellationToken)
            };
        }, cancellationToken);

        private async ValueTask<Document> AddDocumentAsync(
            ApprovalView approvalView,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            Guid documentId = await this.identifierBroker.GetIdentifierAsync();

            var document = new Document
            {
                Id = documentId,
                TenantId = SampleTenant.Id,
                OriginalDocumentId = documentId,
                Version = 1,
                Name = approvalView.DocumentName,
                ContentType = "application/pdf",
                CreatedDate = now
            };

            using var content = new MemoryStream(approvalView.Content);

            return await this.signaryxBroker.AddDocumentAsync(document, content, cancellationToken);
        }

        private async ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            ApprovalView approvalView,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            var signatureIdentity = new SignatureIdentity
            {
                Id = await this.identifierBroker.GetIdentifierAsync(),
                TenantId = SampleTenant.Id,
                UserId = approvalView.ApproverId,
                Name = approvalView.ApproverName,
                Title = approvalView.ApproverTitle,
                Image = approvalView.SignatureImage,
                EffectiveDate = now,
                CreatedDate = now
            };

            return await this.signaryxBroker.AddSignatureIdentityAsync(signatureIdentity, cancellationToken);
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
