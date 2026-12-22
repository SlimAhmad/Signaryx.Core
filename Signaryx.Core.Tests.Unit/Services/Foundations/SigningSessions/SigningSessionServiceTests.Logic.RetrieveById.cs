// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningSessionByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession randomSigningSession = CreateRandomSigningSession(randomDateTimeOffset);
            Guid inputSigningSessionId = randomSigningSession.Id;
            SigningSession selectedSigningSession = randomSigningSession;
            SigningSession expectedSigningSession = selectedSigningSession.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(selectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
