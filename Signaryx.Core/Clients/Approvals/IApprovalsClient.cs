// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Clients.Approvals
{
    public interface IApprovalsClient
    {
        /// <summary>
        /// Stamps the approver's saved signature on a document and stores the result as its next version.
        /// Confirm who the approver is first.
        /// </summary>
        ValueTask<Document> ApproveDocumentAsync(
            Approval approval,
            PdfStamp stamp,
            Guid stampedDocumentId,
            CancellationToken cancellationToken = default);
    }
}
