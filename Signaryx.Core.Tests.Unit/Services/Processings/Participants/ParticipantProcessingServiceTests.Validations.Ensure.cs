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
    }
}
