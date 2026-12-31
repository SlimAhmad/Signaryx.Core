// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;

namespace Signaryx.Core.Brokers.SigningCodeSenders
{
    internal class SigningCodeSenderBroker : ISigningCodeSenderBroker
    {
        private readonly ISigningCodeSender signingCodeSender;

        public SigningCodeSenderBroker(ISigningCodeSender signingCodeSender) =>
            this.signingCodeSender = signingCodeSender;

        public async ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default) =>
            await this.signingCodeSender.SendSigningCodeAsync(signingCodeMessage, cancellationToken);
    }
}
