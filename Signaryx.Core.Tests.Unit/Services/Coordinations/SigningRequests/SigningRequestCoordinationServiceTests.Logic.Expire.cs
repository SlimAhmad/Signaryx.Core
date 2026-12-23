// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldExpireSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction inputAction = CreateRandomSigningAction();
            SigningSession changedSigningSession = CreateRandomSigningSession();
            SigningSession expectedSigningSession = changedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.ExpireSigningSessionAsync(inputAction, randomCancellationToken))
                    .ReturnsAsync(changedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingRequestCoordinationService.ExpireSigningSessionAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.ExpireSigningSessionAsync(inputAction, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
