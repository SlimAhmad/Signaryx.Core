// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Protections;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;

namespace Signaryx.AspNetCore.Services.Foundations.SignerTokens
{
    internal partial class SignerTokenService : ISignerTokenService
    {
        private readonly IProtectionBroker protectionBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignerTokenService(
            IProtectionBroker protectionBroker,
            ILoggingBroker loggingBroker)
        {
            this.protectionBroker = protectionBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<string> AddSignerTokenAsync(
            Signer signer,
            DateTimeOffset expirationDate,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signer> RetrieveSignerByTokenAsync(
            string signerToken,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
