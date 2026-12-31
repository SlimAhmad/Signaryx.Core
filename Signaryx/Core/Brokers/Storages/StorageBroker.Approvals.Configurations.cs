// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureApprovals(EntityTypeBuilder<Approval> model)
        {
            model.ToTable("Approvals");
            model.HasKey(approval => approval.Id);
            model.Property(approval => approval.Id).ValueGeneratedNever();

            model.Property(approval => approval.DocumentHash)
                .IsRequired()
                .HasMaxLength(64);

            model.Property(approval => approval.ApproverId)
                .IsRequired()
                .HasMaxLength(255);

            model.HasIndex(approval => approval.TenantId);

            model.HasIndex(approval => approval.DocumentId)
                .IsUnique();
        }
    }
}
