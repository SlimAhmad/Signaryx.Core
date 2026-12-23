// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<SigningSession> InsertSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> SelectSigningSessionByIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> UpdateSigningSessionAsync(
            SigningSession signingSession,
            SigningSession storageSigningSession,
            CancellationToken cancellationToken = default);

        ValueTask<List<SigningSession>> SelectSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default);
    }
}
