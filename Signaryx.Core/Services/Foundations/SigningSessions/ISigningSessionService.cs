// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Foundations.SigningSessions
{
    internal interface ISigningSessionService
    {
        ValueTask<SigningSession> AddSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> ModifySigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default);

        ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default);
    }
}
