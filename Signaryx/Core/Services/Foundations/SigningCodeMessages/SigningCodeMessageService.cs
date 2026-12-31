// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.SigningCodeSenders;

namespace Signaryx.Core.Services.Foundations.SigningCodeMessages
{
    internal partial class SigningCodeMessageService : ISigningCodeMessageService
    {
        private readonly ISigningCodeSenderBroker signingCodeSenderBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningCodeMessageService(
            ISigningCodeSenderBroker signingCodeSenderBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingCodeSenderBroker = signingCodeSenderBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningCodeMessage> SendSigningCodeMessageAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningCodeMessage(signingCodeMessage);

            await this.signingCodeSenderBroker.SendSigningCodeAsync(
                signingCodeMessage, cancellationToken);

            return signingCodeMessage;
        }, cancellationToken);
    }
}
