// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Clients.SigningCodes
{
    public interface ISigningCodesClient
    {
        /// <summary>
        /// Sends a new one-time code to a participant whose turn it is, and returns when the code expires.
        /// Earlier codes stop working. Confirm that the request is allowed first.
        /// </summary>
        ValueTask<DateTimeOffset> SendSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks the code that a participant entered. The participant can then sign or decline for 30 minutes.
        /// </summary>
        ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default);
    }
}
