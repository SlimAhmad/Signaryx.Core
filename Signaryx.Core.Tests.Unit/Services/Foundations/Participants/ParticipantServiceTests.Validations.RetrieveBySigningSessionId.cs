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
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveBySigningSessionIdIfSigningSessionIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Required");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsBySigningSessionIdTask =
                this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    invalidSigningSessionId, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    retrieveParticipantsBySigningSessionIdTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
