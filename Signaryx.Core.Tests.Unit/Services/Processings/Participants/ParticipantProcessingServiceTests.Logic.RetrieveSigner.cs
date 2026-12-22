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
        public async Task ShouldRetrieveSignerAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            Participant earlierParticipant =
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 1, ParticipantStatus.Signed);

            Participant pendingParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 2);
            Participant laterParticipant = CreateRandomParticipant(inputSigningSessionId, signingOrder: 3);

            List<Participant> retrievedParticipants =
                [laterParticipant, pendingParticipant, earlierParticipant];

            Guid inputParticipantId = pendingParticipant.Id;
            Participant expectedParticipant = pendingParticipant.DeepClone();

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            Participant actualParticipant =
                await this.participantProcessingService.RetrieveSignerAsync(
                    inputSigningSessionId, inputParticipantId, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
