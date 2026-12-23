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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningSessionsByStatusAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            SigningSessionStatus inputStatus = SigningSessionStatus.InProgress;
            List<SigningSession> retrievedSigningSessions = [CreateRandomSigningSession(inputStatus)];
            List<SigningSession> expectedSigningSessions = retrievedSigningSessions.DeepClone();

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSessions);

            // when
            List<SigningSession> actualSigningSessions =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken);

            // then
            actualSigningSessions.Should().BeEquivalentTo(expectedSigningSessions);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
