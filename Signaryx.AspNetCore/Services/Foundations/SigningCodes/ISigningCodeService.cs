// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningCodes
{
    public interface ISigningCodeService
    {
        ValueTask<DateTimeOffset> AddSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default);
    }
}
