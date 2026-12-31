// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;

namespace Signaryx.Core.Clients.ApprovedSignings
{
    public interface IApprovedSigningsClient
    {
        /// <summary>
        /// Stamps the approver's saved signature on a document, stores the result as its next version, and opens
        /// that version for the other people to sign, through a signing vendor if the session names one. Confirm
        /// who the approver is first. If it fails halfway, repeat the request with the same ids.
        /// </summary>
        ValueTask<SigningSession> ApproveAndSendDocumentAsync(
            ApprovedSigning approvedSigning,
            CancellationToken cancellationToken = default);
    }
}
