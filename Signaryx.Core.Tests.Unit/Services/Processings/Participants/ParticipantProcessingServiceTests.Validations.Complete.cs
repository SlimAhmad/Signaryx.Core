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
        public async Task ShouldThrowValidationExceptionOnCompleteIfInputIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;
            Guid invalidParticipantId = Guid.Empty;
            ParticipantStatus invalidStatus = ParticipantStatus.Pending;

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Required");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Id),
                values: "Required");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Status),
                values: "Must be Signed or Declined");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            // when
            ValueTask<Participant> completeParticipantTask =
                this.participantProcessingService.CompleteParticipantAsync(
                    invalidSigningSessionId, invalidParticipantId, invalidStatus, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    completeParticipantTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnCompleteIfParticipantIsNotFoundAndLogItAsync()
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
            ValueTask<Participant> completeParticipantTask =
                this.participantProcessingService.CompleteParticipantAsync(
                    someSigningSessionId, someParticipantId, ParticipantStatus.Signed, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    completeParticipantTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnCompleteIfItIsNotTheirTurnAndLogItAsync(
            ParticipantStatus invalidStatus)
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
            ValueTask<Participant> completeParticipantTask =
                this.participantProcessingService.CompleteParticipantAsync(
                    someSigningSessionId, laterParticipant.Id, invalidStatus, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    completeParticipantTask.AsTask);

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
        [InlineData(null, ParticipantStatus.Signed)]
        [InlineData(null, ParticipantStatus.Declined)]
        [InlineData(1801, ParticipantStatus.Signed)]
        public async Task ShouldThrowValidationExceptionOnCompleteIfCodeIsNotConfirmedAndLogItAsync(
            int? secondsSinceConfirmed,
            ParticipantStatus someStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid someSigningSessionId = Guid.NewGuid();
            Participant someParticipant = CreateRandomParticipant(someSigningSessionId);
            someParticipant.RequiresCode = true;

            someParticipant.ConfirmedDate = secondsSinceConfirmed is null
                ? null
                : randomDateTimeOffset.AddSeconds(-secondsSinceConfirmed.Value);

            List<Participant> retrievedParticipants = [someParticipant];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.ConfirmedDate),
                values: "Confirm a one-time code first");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            ValueTask<Participant> completeParticipantTask =
                this.participantProcessingService.CompleteParticipantAsync(
                    someSigningSessionId, someParticipant.Id, someStatus, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    completeParticipantTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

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
