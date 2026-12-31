// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Clients.SigningReminders
{
    public interface ISigningRemindersClient
    {
        /// <summary>
        /// Reminds everyone whose turn it is to sign and who has waited for 23 hours or more since their turn
        /// came or since their last reminder. Returns the people it reminded. Safe to call as often as you
        /// like.
        /// </summary>
        ValueTask<List<Participant>> RemindSignersAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
