// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignerIfIdsAreInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;
            Guid invalidParticipantId = Guid.Empty;

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Required");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Id),
                values: "Required");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.participantProcessingService.RetrieveSignerAsync(
                    invalidSigningSessionId, invalidParticipantId, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignerIfParticipantIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Guid someParticipantId = Guid.NewGuid();
            List<Participant> otherParticipants = [CreateRandomParticipant(someSigningSessionId)];

            var notFoundParticipantProcessingException =
                new NotFoundParticipantProcessingException(
                    message: $"Participant with id {someParticipantId} was not found in this signing session.");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: notFoundParticipantProcessingException);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(otherParticipants);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.participantProcessingService.RetrieveSignerAsync(
                    someSigningSessionId, someParticipantId, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(ParticipantStatus.Signed)]
        [InlineData(ParticipantStatus.Declined)]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignerIfAlreadyCompletedAndLogItAsync(
            ParticipantStatus invalidStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            Participant completedParticipant =
                CreateRandomParticipant(someSigningSessionId, signingOrder: 1, invalidStatus);

            List<Participant> retrievedParticipants = [completedParticipant];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Status),
                values: "Already signed or declined");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.participantProcessingService.RetrieveSignerAsync(
                    someSigningSessionId, completedParticipant.Id, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignerIfItIsNotTheirTurnAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Participant earlierParticipant = CreateRandomParticipant(someSigningSessionId, signingOrder: 1);
            Participant laterParticipant = CreateRandomParticipant(someSigningSessionId, signingOrder: 2);
            List<Participant> retrievedParticipants = [earlierParticipant, laterParticipant];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.SigningOrder),
                values: "Earlier participants must sign first");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.participantProcessingService.RetrieveSignerAsync(
                    someSigningSessionId, laterParticipant.Id, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
