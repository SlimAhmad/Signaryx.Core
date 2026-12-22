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
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfParticipantIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant nullParticipant = null;

            var nullParticipantException =
                new NullParticipantException(
                    message: "Participant is null.");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: nullParticipantException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    nullParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
