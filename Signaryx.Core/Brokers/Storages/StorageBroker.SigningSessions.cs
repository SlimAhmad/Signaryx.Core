// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
