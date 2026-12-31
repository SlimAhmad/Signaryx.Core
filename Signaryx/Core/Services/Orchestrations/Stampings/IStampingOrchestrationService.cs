// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Services.Orchestrations.Stampings
{
    internal interface IStampingOrchestrationService
    {
        ValueTask<Stream> StampApprovedPdfAsync(
            Approval approval,
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default);

        ValueTask<Approval> VerifyApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken = default);
    }
}
