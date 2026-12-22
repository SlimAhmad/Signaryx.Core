// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Services.Foundations.Participants
{
    internal interface IParticipantService
    {
        ValueTask<Participant> AddParticipantAsync(
            Participant participant,
            CancellationToken cancellationToken = default);

        ValueTask<List<Participant>> RetrieveParticipantsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> ModifyParticipantAsync(
            Participant participant,
            CancellationToken cancellationToken = default);
    }
}
