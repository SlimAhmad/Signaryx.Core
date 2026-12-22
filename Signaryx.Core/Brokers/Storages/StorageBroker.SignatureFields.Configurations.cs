// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureSignatureFields(EntityTypeBuilder<SignatureField> model)
        {
            model.ToTable("SignatureFields");
            model.HasKey(signatureField => signatureField.Id);
            model.Property(signatureField => signatureField.Id).ValueGeneratedNever();

            // A field is signed once, so a second signature never replaces the first.
            model.Property(signatureField => signatureField.SignedDate)
                .IsConcurrencyToken();

            model.HasIndex(signatureField => signatureField.TenantId);
            model.HasIndex(signatureField => signatureField.SigningSessionId);
        }
    }
}
