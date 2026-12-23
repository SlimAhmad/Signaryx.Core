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
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        [Theory]
        [InlineData(ParticipantStatus.Signed)]
        [InlineData(ParticipantStatus.Declined)]
        public async Task ShouldCompleteParticipantAsync(ParticipantStatus inputStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            Participant earlierParticipant =
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 1, ParticipantStatus.Signed);

            Participant pendingParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 2);
            Participant parallelParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 2);
            Participant laterParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 3);

            List<Participant> retrievedParticipants =
                [laterParticipant, parallelParticipant, pendingParticipant, earlierParticipant];

            Guid inputParticipantId = pendingParticipant.Id;
            Participant completedParticipant = pendingParticipant.DeepClone();
            completedParticipant.Status = inputStatus;
            completedParticipant.CompletedDate = randomDateTimeOffset;
            Participant modifiedParticipant = completedParticipant.DeepClone();
            Participant expectedParticipant = modifiedParticipant.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            this.participantServiceMock.Setup(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(completedParticipant)), randomCancellationToken))
                    .ReturnsAsync(modifiedParticipant);

            // when
            Participant actualParticipant =
                await this.participantProcessingService.CompleteParticipantAsync(
                    inputSigningSessionId, inputParticipantId, inputStatus, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(completedParticipant)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnParticipantOnCompleteIfAlreadyCompletedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            Participant completedParticipant =
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 1, ParticipantStatus.Signed);

            List<Participant> retrievedParticipants = [completedParticipant];
            Guid inputParticipantId = completedParticipant.Id;
            Participant expectedParticipant = completedParticipant.DeepClone();

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            Participant actualParticipant =
                await this.participantProcessingService.CompleteParticipantAsync(
                    inputSigningSessionId, inputParticipantId, ParticipantStatus.Signed, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(ParticipantStatus.Signed)]
        [InlineData(ParticipantStatus.Declined)]
        public async Task ShouldCompleteParticipantIfCodeIsConfirmedAsync(ParticipantStatus inputStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            Participant earlierParticipant =
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 1, ParticipantStatus.Signed);

            Participant pendingParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 2);
            Participant parallelParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 2);
            Participant laterParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 3);

            List<Participant> retrievedParticipants =
                [laterParticipant, parallelParticipant, pendingParticipant, earlierParticipant];

            pendingParticipant.RequiresCode = true;
            pendingParticipant.ConfirmedDate = randomDateTimeOffset.AddMinutes(-30);
            Guid inputParticipantId = pendingParticipant.Id;
            Participant completedParticipant = pendingParticipant.DeepClone();
            completedParticipant.Status = inputStatus;
            completedParticipant.CompletedDate = randomDateTimeOffset;
            Participant modifiedParticipant = completedParticipant.DeepClone();
            Participant expectedParticipant = modifiedParticipant.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            this.participantServiceMock.Setup(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(completedParticipant)), randomCancellationToken))
                    .ReturnsAsync(modifiedParticipant);

            // when
            Participant actualParticipant =
                await this.participantProcessingService.CompleteParticipantAsync(
                    inputSigningSessionId, inputParticipantId, inputStatus, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.ModifyParticipantAsync(
                    It.Is(SameParticipantAs(completedParticipant)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
