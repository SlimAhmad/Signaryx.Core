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
        public async Task ShouldAddParticipantsOnEnsureAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            Participant firstParticipant = CreateRandomParticipant(inputSigningSessionId);
            Participant secondParticipant = CreateRandomParticipant(inputSigningSessionId);
            List<Participant> inputParticipants = [firstParticipant, secondParticipant];
            List<Participant> retrievedParticipants = [];
            List<Participant> expectedParticipants = inputParticipants.DeepClone();

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            this.participantServiceMock.Setup(service =>
                service.AddParticipantAsync(firstParticipant, randomCancellationToken))
                    .ReturnsAsync(firstParticipant);

            this.participantServiceMock.Setup(service =>
                service.AddParticipantAsync(secondParticipant, randomCancellationToken))
                    .ReturnsAsync(secondParticipant);

            // when
            List<Participant> actualParticipants =
                await this.participantProcessingService.EnsureParticipantsAsync(
                    inputSigningSessionId, inputParticipants, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.AddParticipantAsync(firstParticipant, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.AddParticipantAsync(secondParticipant, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldOnlyAddMissingParticipantsOnEnsureAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            Participant firstParticipant = CreateRandomParticipant(inputSigningSessionId);
            Participant secondParticipant = CreateRandomParticipant(inputSigningSessionId);
            List<Participant> inputParticipants = [firstParticipant, secondParticipant];
            Participant existingParticipant = firstParticipant.DeepClone();
            existingParticipant.CreatedDate = GetRandomDateTimeOffset();
            List<Participant> retrievedParticipants = [existingParticipant];

            List<Participant> expectedParticipants =
                [existingParticipant.DeepClone(), secondParticipant.DeepClone()];

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            this.participantServiceMock.Setup(service =>
                service.AddParticipantAsync(secondParticipant, randomCancellationToken))
                    .ReturnsAsync(secondParticipant);

            // when
            List<Participant> actualParticipants =
                await this.participantProcessingService.EnsureParticipantsAsync(
                    inputSigningSessionId, inputParticipants, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantServiceMock.Verify(service =>
                service.AddParticipantAsync(secondParticipant, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
