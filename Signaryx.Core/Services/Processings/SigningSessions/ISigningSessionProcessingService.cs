// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal interface ISigningSessionProcessingService
    {
        ValueTask<SigningSession> EnsureSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken = default);
    }
}
