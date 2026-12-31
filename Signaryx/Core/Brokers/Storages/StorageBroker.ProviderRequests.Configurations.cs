// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureProviderRequests(EntityTypeBuilder<ProviderRequest> model)
        {
            model.ToTable("ProviderRequests");
            model.HasKey(providerRequest => providerRequest.Id);
            model.Property(providerRequest => providerRequest.Id).ValueGeneratedNever();

            model.Property(providerRequest => providerRequest.ProviderName)
                .IsRequired()
                .HasMaxLength(100);

            model.Property(providerRequest => providerRequest.Reference)
                .HasMaxLength(255);

            // Two repeated requests cannot both be sent to the provider.
            model.Property(providerRequest => providerRequest.UpdatedDate)
                .IsConcurrencyToken();

            model.HasIndex(providerRequest => providerRequest.TenantId);
        }
    }
}
