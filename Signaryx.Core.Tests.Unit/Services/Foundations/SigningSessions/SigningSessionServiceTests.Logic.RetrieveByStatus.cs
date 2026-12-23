// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
        public async Task ShouldRetrieveSigningSessionsByStatusAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            SigningSessionStatus inputStatus = SigningSessionStatus.InProgress;

            List<SigningSession> randomSigningSessions =
            [
                CreateRandomSigningSession(GetRandomDateTimeOffset()),
                CreateRandomSigningSession(GetRandomDateTimeOffset())
            ];

            List<SigningSession> selectedSigningSessions = randomSigningSessions;
            List<SigningSession> expectedSigningSessions = selectedSigningSessions.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionsByStatusAsync(inputTenantId, inputStatus, randomCancellationToken))
                    .ReturnsAsync(selectedSigningSessions);

            // when
            List<SigningSession> actualSigningSessions =
                await this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken);

            // then
            actualSigningSessions.Should().BeEquivalentTo(expectedSigningSessions);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionsByStatusAsync(inputTenantId, inputStatus, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
