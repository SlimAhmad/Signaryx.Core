// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.ApprovalViews;

namespace Signaryx.Blazor.Services.Views.ApprovalViews
{
    internal interface IApprovalViewService
    {
        ValueTask<ApprovalDocumentView> RetrieveDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken = default);

        /// <summary>Returns the new version, which has the saved signature on it.</summary>
        ValueTask<ApprovalDocumentView> ApproveDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken = default);
    }
}
