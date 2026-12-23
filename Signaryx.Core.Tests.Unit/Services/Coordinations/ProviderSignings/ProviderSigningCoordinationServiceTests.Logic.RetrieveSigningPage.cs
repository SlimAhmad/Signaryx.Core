// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Guid inputParticipantId = Guid.NewGuid();
            var signingPage = new Uri("https://example.com/s/some-page");
            Uri expectedSigningPage = signingPage;
            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningPageAsync(
                    inputSigningSessionId, inputParticipantId, randomCancellationToken))
                    .ReturnsAsync(signingPage);

            // when
            Uri actualSigningPage =
                await this.providerSigningCoordinationService.RetrieveSigningPageAsync(
                    inputTenantId, inputSigningSessionId, inputParticipantId, randomCancellationToken);

            // then
            actualSigningPage.Should().BeSameAs(expectedSigningPage);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningPageAsync(
                    inputSigningSessionId, inputParticipantId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
