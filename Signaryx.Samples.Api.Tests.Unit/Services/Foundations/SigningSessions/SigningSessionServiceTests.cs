// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using Moq;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Brokers.Signaryxes;
using Signaryx.Samples.Api.Services.Foundations.SigningSessions;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly ISigningSessionService signingSessionService;

        public SigningSessionServiceTests()
        {
            this.signingSessionService = new SigningSessionService(
                this.signaryxBrokerMock.Object,
                this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private void VerifyNoOtherCalls()
        {
            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
