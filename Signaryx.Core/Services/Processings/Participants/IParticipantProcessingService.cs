// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Services.Processings.Participants
{
    internal interface IParticipantProcessingService
    {
        ValueTask<List<Participant>> EnsureParticipantsAsync(
            Guid signingSessionId,
            List<Participant> participants,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> CompleteParticipantAsync(
            Guid signingSessionId,
            Guid participantId,
            ParticipantStatus status,
            CancellationToken cancellationToken = default);

        ValueTask<bool> HaveAllParticipantsSignedAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> RetrieveSignerAsync(
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> ConfirmParticipantAsync(
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default);

        ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
