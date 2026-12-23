// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        private static void ConfigureParticipants(EntityTypeBuilder<Participant> model)
        {
            model.ToTable("Participants");
            model.HasKey(participant => participant.Id);
            model.Property(participant => participant.Id).ValueGeneratedNever();

            model.Property(participant => participant.Name)
                .IsRequired()
                .HasMaxLength(255);

            model.Property(participant => participant.Email)
                .IsRequired()
                .HasMaxLength(320);

            model.Property(participant => participant.Role)
                .HasMaxLength(255);

            // A participant cannot both sign and decline.
            model.Property(participant => participant.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsConcurrencyToken();

            // Two reminders cannot both go out at the same moment.
            model.Property(participant => participant.RemindedDate)
                .IsConcurrencyToken();

            model.HasIndex(participant => participant.TenantId);
            model.HasIndex(participant => participant.SigningSessionId);
        }
    }
}
