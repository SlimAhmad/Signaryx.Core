// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    // Keeps each message instead of sending it, so that a test can read the code as the signer would.
    public class SigningCodeSender : ISigningCodeSender
    {
        private readonly ConcurrentDictionary<Guid, SigningCodeMessage> latestMessages = new();

        public ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default)
        {
            this.latestMessages[signingCodeMessage.ParticipantId] = signingCodeMessage;

            return ValueTask.CompletedTask;
        }

        public SigningCodeMessage GetLatestMessage(Guid participantId) =>
            this.latestMessages[participantId];
    }
}
