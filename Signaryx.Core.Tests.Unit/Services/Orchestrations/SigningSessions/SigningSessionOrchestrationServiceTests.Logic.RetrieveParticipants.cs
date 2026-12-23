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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveParticipantsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            List<Participant> retrievedParticipants = [new Participant { Id = Guid.NewGuid() }];
            List<Participant> expectedParticipants = retrievedParticipants.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.participantProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
