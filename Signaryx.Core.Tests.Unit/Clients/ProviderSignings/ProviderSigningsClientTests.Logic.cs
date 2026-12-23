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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Clients.ProviderSignings
{
    public partial class ProviderSigningsClientTests
    {
        [Fact]
        public async Task ShouldSendSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedSigningSession = new SigningSession();

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.SendSigningSessionAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningsClient.SendSigningSessionAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.SendSigningSessionAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRefreshSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedSigningSession = new SigningSession();

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningsClient.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
