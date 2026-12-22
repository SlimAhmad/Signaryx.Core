// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
    }
}
