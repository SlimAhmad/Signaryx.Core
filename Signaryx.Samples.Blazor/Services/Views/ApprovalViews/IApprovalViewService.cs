// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;

namespace Signaryx.Samples.Blazor.Services.Views.ApprovalViews
{
    public interface IApprovalViewService
    {
        ValueTask<ApprovedDocumentView> ApproveDocumentAsync(
            ApprovalView approvalView,
            CancellationToken cancellationToken = default);
    }
}
