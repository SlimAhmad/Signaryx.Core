// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSignerAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.InProgress);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset.AddDays(1);
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            var signer = new Participant { Name = GetRandomString(), RequiresCode = true };
            Participant expectedParticipant = signer.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.participantProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignerAsync(
                    inputAction.SigningSessionId, inputAction.ParticipantId.Value, randomCancellationToken))
                    .ReturnsAsync(signer);

            // when
            Participant actualParticipant =
                await this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    inputAction, randomCancellationToken);

            // then
            actualParticipant.Should().BeEquivalentTo(expectedParticipant);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.RetrieveSignerAsync(
                    inputAction.SigningSessionId, inputAction.ParticipantId.Value, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
