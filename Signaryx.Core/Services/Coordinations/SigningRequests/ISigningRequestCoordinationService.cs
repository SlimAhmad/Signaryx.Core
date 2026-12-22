// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal interface ISigningRequestCoordinationService
    {
        ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            CancellationToken cancellationToken = default);
    }
}
