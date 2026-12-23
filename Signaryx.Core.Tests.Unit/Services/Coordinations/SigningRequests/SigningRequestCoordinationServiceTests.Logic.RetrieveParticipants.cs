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

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveParticipantsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();

            List<Participant> retrievedParticipants =
                [new Participant { Name = GetRandomString() }];

            List<Participant> expectedParticipants = retrievedParticipants.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.signingRequestCoordinationService.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeEquivalentTo(expectedParticipants);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
