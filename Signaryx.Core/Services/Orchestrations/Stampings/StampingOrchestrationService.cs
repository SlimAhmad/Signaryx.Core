// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Approvals;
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
            throw new NotImplementedException();
    }
}
