// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<Participant> Participants { get; set; }

        public async ValueTask<Participant> InsertParticipantAsync(
            Participant participant,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(participant, cancellationToken);

        public async ValueTask<List<Participant>> SelectParticipantsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await SelectAllAsync<Participant>(
                participant => participant.SigningSessionId == signingSessionId, cancellationToken);

        public async ValueTask<Participant> SelectParticipantByIdAsync(
            Guid participantId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<Participant>(
                participant => participant.Id == participantId, cancellationToken);

        public async ValueTask<Participant> UpdateParticipantAsync(
            Participant participant,
            Participant storageParticipant,
            CancellationToken cancellationToken = default) =>
            await UpdateAsync(participant, storageParticipant, cancellationToken);
    }
}
