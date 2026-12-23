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
        [Fact]
        public async Task ShouldRetrieveParticipantsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            List<Participant> retrievedParticipants = [CreateRandomParticipant(inputSigningSessionId)];
            List<Participant> expectedParticipants = retrievedParticipants.DeepClone();

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.participantProcessingService.RetrieveParticipantsAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
