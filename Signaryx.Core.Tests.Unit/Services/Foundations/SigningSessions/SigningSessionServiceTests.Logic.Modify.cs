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
        public async Task ShouldModifySigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession randomSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession inputSigningSession = randomSigningSession;
            SigningSession storageSigningSession = CreateStorageSigningSession(inputSigningSession);
            SigningSession updatedSigningSession = inputSigningSession.DeepClone();
            SigningSession expectedSigningSession = updatedSigningSession.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(inputSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(inputSigningSession, storageSigningSession, randomCancellationToken))
                    .ReturnsAsync(updatedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionService.ModifySigningSessionAsync(
                    inputSigningSession, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(inputSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
