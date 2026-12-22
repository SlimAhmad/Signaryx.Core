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
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfParticipantsIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            List<Participant> nullParticipants = null;

            var nullParticipantProcessingException =
                new NullParticipantProcessingException(
                    message: "Participants are null.");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: nullParticipantProcessingException);

            // when
            ValueTask<List<Participant>> ensureParticipantsTask =
                this.participantProcessingService.EnsureParticipantsAsync(
                    someSigningSessionId, nullParticipants, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    ensureParticipantsTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnEnsureIfParticipantsAreInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;
            List<Participant> invalidParticipants = [];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Required");

            invalidParticipantProcessingException.AddData(
                key: "participants",
                values: "At least one is required");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            // when
            ValueTask<List<Participant>> ensureParticipantsTask =
                this.participantProcessingService.EnsureParticipantsAsync(
                    invalidSigningSessionId, invalidParticipants, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    ensureParticipantsTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnEnsureIfParticipantsDoNotFitTheSessionAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Participant strayParticipant = CreateRandomParticipant(signingSessionId: Guid.NewGuid());
            Participant repeatedParticipant = CreateRandomParticipant(someSigningSessionId);

            List<Participant> invalidParticipants =
                [strayParticipant, repeatedParticipant, repeatedParticipant.DeepClone()];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Must be the same for every participant");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Id),
                values: "Must be different for every participant");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            // when
            ValueTask<List<Participant>> ensureParticipantsTask =
                this.participantProcessingService.EnsureParticipantsAsync(
                    someSigningSessionId, invalidParticipants, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    ensureParticipantsTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnEnsureIfExistingParticipantDiffersAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Participant someParticipant = CreateRandomParticipant(someSigningSessionId);
            List<Participant> someParticipants = [someParticipant];

            Participant differentParticipant =
                CreateRandomParticipant(someSigningSessionId, signingOrder: 2);

            differentParticipant.Id = someParticipant.Id;
            List<Participant> retrievedParticipants = [differentParticipant];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.TenantId),
                values: "Does not match the existing participant");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Name),
                values: "Does not match the existing participant");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Email),
                values: "Does not match the existing participant");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.Role),
                values: "Does not match the existing participant");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.SigningOrder),
                values: "Does not match the existing participant");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            ValueTask<List<Participant>> ensureParticipantsTask =
                this.participantProcessingService.EnsureParticipantsAsync(
                    someSigningSessionId, someParticipants, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    ensureParticipantsTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnEnsureIfRequiresCodeDiffersAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Participant someParticipant = CreateRandomParticipant(someSigningSessionId);
            List<Participant> someParticipants = [someParticipant];
            Participant differentParticipant = someParticipant.DeepClone();
            differentParticipant.RequiresCode = true;
            List<Participant> retrievedParticipants = [differentParticipant];

            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantProcessingException.AddData(
                key: nameof(Participant.RequiresCode),
                values: "Does not match the existing participant");

            var expectedException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantProcessingException);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            ValueTask<List<Participant>> ensureParticipantsTask =
                this.participantProcessingService.EnsureParticipantsAsync(
                    someSigningSessionId, someParticipants, randomCancellationToken);

            ParticipantProcessingValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingValidationException>(
                    ensureParticipantsTask.AsTask);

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
