// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureSignatureIdentities(EntityTypeBuilder<SignatureIdentity> model)
        {
            model.ToTable("SignatureIdentities");
            model.HasKey(signatureIdentity => signatureIdentity.Id);
            model.Property(signatureIdentity => signatureIdentity.Id).ValueGeneratedNever();

            model.Property(signatureIdentity => signatureIdentity.UserId)
                .IsRequired()
                .HasMaxLength(255);

            model.Property(signatureIdentity => signatureIdentity.Name)
                .IsRequired()
                .HasMaxLength(255);

            model.Property(signatureIdentity => signatureIdentity.Title)
                .HasMaxLength(255);

            model.Property(signatureIdentity => signatureIdentity.Image)
                .IsRequired();

            model.HasIndex(signatureIdentity => signatureIdentity.TenantId);
        }
    }
}
