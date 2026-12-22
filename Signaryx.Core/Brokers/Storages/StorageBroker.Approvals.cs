// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<Approval> Approvals { get; set; }

        public async ValueTask<Approval> InsertApprovalAsync(
            Approval approval,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(approval, cancellationToken);
    }
}
