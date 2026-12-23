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

            // A signing session has one signed document.
            model.HasIndex(document => document.SigningSessionId)
                .IsUnique();
        }
    }
}
