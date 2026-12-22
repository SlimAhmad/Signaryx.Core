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

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        [Fact]
        public async Task ShouldReturnTrueIfAllParticipantsSignedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            List<Participant> retrievedParticipants =
            [
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 1, ParticipantStatus.Signed),
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 2, ParticipantStatus.Signed)
            ];

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            bool actualResult =
                await this.participantProcessingService.HaveAllParticipantsSignedAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualResult.Should().BeTrue();

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(ParticipantStatus.Pending)]
        [InlineData(ParticipantStatus.Declined)]
        public async Task ShouldReturnFalseIfAnyParticipantHasNotSignedAsync(ParticipantStatus otherStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            List<Participant> retrievedParticipants =
            [
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 1, ParticipantStatus.Signed),
                CreateRandomParticipant(inputSigningSessionId, signingOrder: 2, otherStatus)
            ];

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            bool actualResult =
                await this.participantProcessingService.HaveAllParticipantsSignedAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualResult.Should().BeFalse();

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnFalseIfThereAreNoParticipantsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();
            List<Participant> noParticipants = [];

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noParticipants);

            // when
            bool actualResult =
                await this.participantProcessingService.HaveAllParticipantsSignedAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualResult.Should().BeFalse();

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
