// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<Approval> InsertApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken = default);

        ValueTask<List<Approval>> SelectApprovalsByDocumentIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);
    }
}
