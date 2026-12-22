// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Services.Foundations.Approvals
{
    internal interface IApprovalService
    {
        ValueTask<Approval> AddApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken = default);

        ValueTask<List<Approval>> RetrieveApprovalsByDocumentIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);
    }
}
