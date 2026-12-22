// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
