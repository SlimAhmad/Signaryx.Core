// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldCancelSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            SigningAction providerAction = inputAction.DeepClone();
            providerAction.ProviderName = retrievedSigningSession.ProviderName;
            SigningSession cancelledSigningSession = retrievedSigningSession.DeepClone();
            cancelledSigningSession.Status = SigningSessionStatus.Cancelled;
            SigningSession expectedSigningSession = cancelledSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CancelSigningRequestAsync(retrievedSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(new ProviderRequest());

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CancelSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken))
                    .ReturnsAsync(cancelledSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.CancelSigningSessionAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.CancelSigningRequestAsync(retrievedSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.CancelSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
