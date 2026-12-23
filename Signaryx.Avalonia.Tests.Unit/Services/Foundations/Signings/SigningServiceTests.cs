// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using Moq;
using Signaryx.Avalonia.Brokers.Apis;
using Signaryx.Avalonia.Brokers.Loggings;
using Signaryx.Avalonia.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Tests.Unit.Services.Foundations.Signings
{
    public partial class SigningServiceTests
    {
        private readonly Mock<ISigningApiBroker> signingApiBrokerMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly ISigningService signingService;

        public SigningServiceTests()
        {
            this.signingService = new SigningService(
                signingApiBroker: this.signingApiBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private static string CreateRandomString() =>
            Guid.NewGuid().ToString();

        private void VerifyNoOtherCalls()
        {
            this.signingApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
