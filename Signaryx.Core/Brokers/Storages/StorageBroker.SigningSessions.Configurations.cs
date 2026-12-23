// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureSigningSessions(EntityTypeBuilder<SigningSession> model)
        {
            model.ToTable("SigningSessions");
            model.HasKey(signingSession => signingSession.Id);
            model.Property(signingSession => signingSession.Id).ValueGeneratedNever();

            model.Property(signingSession => signingSession.DocumentHash)
                .IsRequired()
                .HasMaxLength(64);

            // Two requests cannot both move a session on from the same status.
            model.Property(signingSession => signingSession.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsConcurrencyToken();

            model.Property(signingSession => signingSession.ProviderName)
                .HasMaxLength(100);

            model.Property(signingSession => signingSession.CreatedBy)
                .IsRequired()
                .HasMaxLength(255);

            model.HasIndex(signingSession => signingSession.TenantId);
            model.HasIndex(signingSession => signingSession.DocumentId);
        }
    }
}
