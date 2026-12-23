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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningSessionsByStatusAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            SigningSessionStatus inputStatus = SigningSessionStatus.InProgress;
            List<SigningSession> retrievedSigningSessions = [CreateRandomSigningSession()];
            List<SigningSession> expectedSigningSessions = retrievedSigningSessions.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSessions);

            // when
            List<SigningSession> actualSigningSessions =
                await this.signingRequestCoordinationService.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken);

            // then
            actualSigningSessions.Should().BeEquivalentTo(expectedSigningSessions);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
