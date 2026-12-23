// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRefreshSigningSessionOnProcessWebhookAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            var inputSigningWebhook = new SigningWebhook();
            Guid? signingSessionId = retrievedSigningSession.Id;
            var signingReport = new SigningReport { Status = SigningReportStatus.InProgress, Signers = [] };
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken))
                    .ReturnsAsync(signingSessionId);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, retrievedSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(retrievedSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(signingReport);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, retrievedSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(retrievedSigningSession.Id, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldIgnoreSigningWebhookIfItIsAboutSomethingElseAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            var inputSigningWebhook = new SigningWebhook();
            Guid? noSigningSessionId = null;

            this.providerRequestOrchestrationServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken))
                    .ReturnsAsync(noSigningSessionId);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken);

            // then
            actualSigningSession.Should().BeNull();

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
