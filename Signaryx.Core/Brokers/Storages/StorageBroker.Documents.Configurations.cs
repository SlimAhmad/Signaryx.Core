// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureDocuments(EntityTypeBuilder<Document> model)
        {
            model.ToTable("Documents");
            model.HasKey(document => document.Id);
            model.Property(document => document.Id).ValueGeneratedNever();

            model.Property(document => document.Name)
                .IsRequired()
                .HasMaxLength(255);

            model.Property(document => document.ContentType)
                .IsRequired()
                .HasMaxLength(255);

            model.Property(document => document.FileReference)
                .IsRequired()
                .HasMaxLength(1024);

            model.Property(document => document.Hash)
                .IsRequired()
                .HasMaxLength(64);

            model.HasIndex(document => document.TenantId);

            model.HasIndex(document => new { document.OriginalDocumentId, document.Version })
                .IsUnique();

            // Not unique, because renewing the seal of a signed document adds another version for the same session.
            // The first one is stored under the session's id, so it can't be stored twice.
            model.HasIndex(document => document.SigningSessionId);
        }
    }
}
