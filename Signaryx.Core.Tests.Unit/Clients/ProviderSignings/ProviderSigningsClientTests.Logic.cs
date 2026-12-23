// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Documents;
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

        [Fact]
        public async Task ShouldProcessSigningWebhookAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            var inputSigningWebhook = new SigningWebhook();
            var expectedSigningSession = new SigningSession();

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningsClient.ProcessSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.ProcessSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldCancelSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedSigningSession = new SigningSession();

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.CancelSigningSessionAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningsClient.CancelSigningSessionAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.CancelSigningSessionAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldCreateSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedDocument = new Document();

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedDocument);

            // when
            Document actualDocument =
                await this.providerSigningsClient.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeSameAs(expectedDocument);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            Guid inputParticipantId = Guid.NewGuid();
            var expectedSigningPage = new Uri("https://example.com/s/some-page");

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.RetrieveSigningPageAsync(
                    inputTenantId, inputSigningSessionId, inputParticipantId, randomCancellationToken))
                        .ReturnsAsync(expectedSigningPage);

            // when
            Uri actualSigningPage =
                await this.providerSigningsClient.RetrieveSigningPageAsync(
                    inputTenantId, inputSigningSessionId, inputParticipantId, randomCancellationToken);

            // then
            actualSigningPage.Should().BeSameAs(expectedSigningPage);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.RetrieveSigningPageAsync(
                    inputTenantId, inputSigningSessionId, inputParticipantId, randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
