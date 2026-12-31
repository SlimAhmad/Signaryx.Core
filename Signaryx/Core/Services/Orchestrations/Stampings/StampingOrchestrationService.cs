// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Foundations.Approvals;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Services.Orchestrations.Stampings
{
    internal partial class StampingOrchestrationService : IStampingOrchestrationService
    {
        private readonly ISignatureIdentityService signatureIdentityService;
        private readonly IApprovalService approvalService;
        private readonly IPdfService pdfService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public StampingOrchestrationService(
            ISignatureIdentityService signatureIdentityService,
            IApprovalService approvalService,
            IPdfService pdfService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signatureIdentityService = signatureIdentityService;
            this.approvalService = approvalService;
            this.pdfService = pdfService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Stream> StampApprovedPdfAsync(
            Approval approval,
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(approval, name: "Approval");
            ValidateIsNotNull(content, name: "PDF content");
            ValidateIsNotNull(stamp, name: "PDF stamp");

            SignatureIdentity signatureIdentity =
                await this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    approval.SignatureIdentityId, cancellationToken);

            await ValidateSignatureIdentityAsync(signatureIdentity, approval);
            await EnsureApprovalAsync(approval, cancellationToken);

            return await this.pdfService.StampPdfAsync(
                content,
                CreateSignatureStamp(stamp, signatureIdentity.Image),
                cancellationToken);
        }, cancellationToken);

        public ValueTask<Approval> VerifyApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(approval, name: "Approval");

            List<Approval> existingApprovals =
                await this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    approval.DocumentId, cancellationToken);

            ValidateIsApproved(existingApprovals);
            ValidateExistingApprovals(existingApprovals, approval);

            return existingApprovals[0];
        }, cancellationToken);

        // A stamp that failed halfway can be tried again: the approval that was already recorded is used.
        private async ValueTask EnsureApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken)
        {
            List<Approval> existingApprovals =
                await this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    approval.DocumentId, cancellationToken);

            if (existingApprovals.Count == 0)
            {
                await this.approvalService.AddApprovalAsync(
                    approval, cancellationToken);

                return;
            }

            ValidateExistingApprovals(existingApprovals, approval);
        }

        private static PdfStamp CreateSignatureStamp(PdfStamp stamp, byte[] image)
        {
            return new PdfStamp
            {
                Image = image,
                PageNumber = stamp.PageNumber,
                Left = stamp.Left,
                Top = stamp.Top,
                Width = stamp.Width,
                Height = stamp.Height
            };
        }
    }
}
