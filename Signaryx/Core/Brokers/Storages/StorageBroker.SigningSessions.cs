// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<SigningSession> SigningSessions { get; set; }

        public async ValueTask<SigningSession> InsertSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(signingSession, cancellationToken);

        public async ValueTask<SigningSession> SelectSigningSessionByIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<SigningSession>(
                signingSession => signingSession.Id == signingSessionId, cancellationToken);

        public async ValueTask<SigningSession> UpdateSigningSessionAsync(
            SigningSession signingSession,
            SigningSession storageSigningSession,
            CancellationToken cancellationToken = default) =>
            await UpdateAsync(signingSession, storageSigningSession, cancellationToken);

        public async ValueTask<List<SigningSession>> SelectSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default) =>
            await SelectAllAsync<SigningSession>(
                signingSession => signingSession.TenantId == tenantId && signingSession.Status == status,
                cancellationToken);
    }
}
