// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureAuditEvents(EntityTypeBuilder<AuditEvent> model)
        {
            model.ToTable("AuditEvents");
            model.HasKey(auditEvent => auditEvent.Id);
            model.Property(auditEvent => auditEvent.Id).ValueGeneratedNever();

            model.Property(auditEvent => auditEvent.Type)
                .HasConversion<string>()
                .HasMaxLength(50);

            model.Property(auditEvent => auditEvent.ActorId)
                .IsRequired()
                .HasMaxLength(255);

            model.Property(auditEvent => auditEvent.Detail)
                .HasMaxLength(1000);

            model.Property(auditEvent => auditEvent.IpAddress)
                .HasMaxLength(45);

            model.Property(auditEvent => auditEvent.UserAgent)
                .HasMaxLength(512);

            model.Property(auditEvent => auditEvent.DocumentHash)
                .IsRequired()
                .HasMaxLength(64);

            model.Property(auditEvent => auditEvent.PreviousHash)
                .HasMaxLength(64);

            model.Property(auditEvent => auditEvent.Hash)
                .IsRequired()
                .HasMaxLength(64);

            model.HasIndex(auditEvent => auditEvent.TenantId);

            // Two events cannot both follow the same event.
            model.HasIndex(auditEvent => new { auditEvent.SigningSessionId, auditEvent.SequenceNumber })
                .IsUnique();
        }
    }
}
