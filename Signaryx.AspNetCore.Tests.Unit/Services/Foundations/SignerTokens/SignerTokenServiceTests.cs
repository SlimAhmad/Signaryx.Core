// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using Moq;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Protections;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Services.Foundations.SignerTokens;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SignerTokens
{
    public partial class SignerTokenServiceTests
    {
        private readonly Mock<IProtectionBroker> protectionBrokerMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly ISignerTokenService signerTokenService;

        public SignerTokenServiceTests()
        {
            this.signerTokenService = new SignerTokenService(
                this.protectionBrokerMock.Object,
                this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private static Signer CreateRandomSigner()
        {
            return new Signer
            {
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid()
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.protectionBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
