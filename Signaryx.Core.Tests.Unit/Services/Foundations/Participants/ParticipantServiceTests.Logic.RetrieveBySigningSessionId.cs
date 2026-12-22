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

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveParticipantsBySigningSessionIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            List<Participant> randomParticipants =
            [
                CreateRandomParticipant(GetRandomDateTimeOffset()),
                CreateRandomParticipant(GetRandomDateTimeOffset())
            ];

            List<Participant> selectedParticipants = randomParticipants;
            List<Participant> expectedParticipants = selectedParticipants.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(selectedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
