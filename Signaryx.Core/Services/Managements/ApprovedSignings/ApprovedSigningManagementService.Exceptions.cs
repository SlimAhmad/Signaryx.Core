// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Managements.ApprovedSignings
{
    internal partial class ApprovedSigningManagementService
    {
        private static async ValueTask<SigningSession> TryCatch(
            Func<ValueTask<SigningSession>> returningSigningSessionFunction,
            CancellationToken cancellationToken) =>
            await returningSigningSessionFunction();
    }
}
