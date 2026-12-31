// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<Participant> InsertParticipantAsync(
            Participant participant,
            CancellationToken cancellationToken = default);

        ValueTask<List<Participant>> SelectParticipantsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> SelectParticipantByIdAsync(
            Guid participantId,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> UpdateParticipantAsync(
            Participant participant,
            Participant storageParticipant,
            CancellationToken cancellationToken = default);
    }
}
