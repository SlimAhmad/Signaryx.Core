// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureSigningCodes(EntityTypeBuilder<SigningCode> model)
        {
            model.ToTable("SigningCodes");
            model.HasKey(signingCode => signingCode.Id);
            model.Property(signingCode => signingCode.Id).ValueGeneratedNever();

            model.Property(signingCode => signingCode.Hash)
                .IsRequired()
                .HasMaxLength(255);

            // Every attempt counts, also when several arrive at the same moment.
            model.Property(signingCode => signingCode.FailedAttempts)
                .IsConcurrencyToken();

            model.Property(signingCode => signingCode.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsConcurrencyToken();

            model.HasIndex(signingCode => signingCode.TenantId);

            // Requests that arrive at the same moment cannot get around the limits on sending.
            model.HasIndex(signingCode => new { signingCode.ParticipantId, signingCode.SendNumber })
                .IsUnique();
        }
    }
}
