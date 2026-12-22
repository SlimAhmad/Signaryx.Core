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

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Theory]
        [InlineData(SigningSessionStatus.Created, SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Created, SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Created, SigningSessionStatus.Cancelled)]
        [InlineData(SigningSessionStatus.InProgress, SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.InProgress, SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.InProgress, SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.InProgress, SigningSessionStatus.Cancelled)]
        public async Task ShouldChangeSigningSessionStatusAsync(
            SigningSessionStatus currentStatus,
            SigningSessionStatus inputStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession retrievedSigningSession = CreateRandomSigningSession(currentStatus);
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            SigningSession changedSigningSession = retrievedSigningSession.DeepClone();
            changedSigningSession.Status = inputStatus;
            changedSigningSession.UpdatedDate = randomDateTimeOffset;
            SigningSession modifiedSigningSession = changedSigningSession.DeepClone();
            SigningSession expectedSigningSession = modifiedSigningSession.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.signingSessionServiceMock.Setup(service =>
                service.ModifySigningSessionAsync(
                    It.Is(SameSigningSessionAs(changedSigningSession)), randomCancellationToken))
                    .ReturnsAsync(modifiedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    inputSigningSessionId, inputStatus, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionServiceMock.Verify(service =>
                service.ModifySigningSessionAsync(
                    It.Is(SameSigningSessionAs(changedSigningSession)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnSigningSessionOnChangeStatusIfStatusIsAlreadySetAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.Completed);

            Guid inputSigningSessionId = retrievedSigningSession.Id;
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    inputSigningSessionId, SigningSessionStatus.Completed, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
