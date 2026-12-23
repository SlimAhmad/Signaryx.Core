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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRecordSignaturesOnRefreshAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid firstParticipantId = Guid.NewGuid();
            Guid secondParticipantId = Guid.NewGuid();

            var signingReport = new SigningReport
            {
                Status = SigningReportStatus.Completed,
                Signers =
                [
                    new SignerReport
                    {
                        ParticipantId = secondParticipantId,
                        SignedDate = randomDateTimeOffset.AddMinutes(1)
                    },
                    new SignerReport { ParticipantId = firstParticipantId, SignedDate = randomDateTimeOffset }
                ]
            };

            SigningAction firstAction = CreateProviderAction(retrievedSigningSession, firstParticipantId);
            SigningAction secondAction = CreateProviderAction(retrievedSigningSession, secondParticipantId);

            SigningSession completedSigningSession =
                WithStatus(retrievedSigningSession, SigningSessionStatus.Completed);

            SigningSession expectedSigningSession = completedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(signingReport);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(
                    It.Is(SameAs(firstAction)), randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(
                    It.Is(SameAs(secondAction)), randomCancellationToken))
                    .ReturnsAsync(completedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(
                    It.Is(SameAs(firstAction)), randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(
                    It.Is(SameAs(secondAction)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRecordDeclineOnRefreshAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            Guid signedParticipantId = Guid.NewGuid();
            Guid declinedParticipantId = Guid.NewGuid();
            SigningReport signingReport = CreateDeclinedReport(signedParticipantId, declinedParticipantId);
            SigningAction signAction = CreateProviderAction(retrievedSigningSession, signedParticipantId);
            SigningAction declineAction = CreateProviderAction(retrievedSigningSession, declinedParticipantId);

            SigningSession declinedSigningSession =
                WithStatus(retrievedSigningSession, SigningSessionStatus.Declined);

            SigningSession expectedSigningSession = declinedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(signingReport);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(
                    It.Is(SameAs(signAction)), randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.DeclineDocumentAsync(
                    It.Is(SameAs(declineAction)), randomCancellationToken))
                    .ReturnsAsync(declinedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(
                    It.Is(SameAs(signAction)), randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.DeclineDocumentAsync(
                    It.Is(SameAs(declineAction)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotRecordSignaturesOnRefreshIfAlreadyDeclinedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            retrievedSigningSession.Status = SigningSessionStatus.Declined;
            Guid declinedParticipantId = Guid.NewGuid();

            SigningReport signingReport =
                CreateDeclinedReport(signedParticipantId: Guid.NewGuid(), declinedParticipantId);

            SigningAction declineAction = CreateProviderAction(retrievedSigningSession, declinedParticipantId);
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(signingReport);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.DeclineDocumentAsync(
                    It.Is(SameAs(declineAction)), randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.DeclineDocumentAsync(
                    It.Is(SameAs(declineAction)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldExpireSigningSessionOnRefreshIfProviderExpiredItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            var signingReport = new SigningReport { Status = SigningReportStatus.Expired, Signers = [] };
            SigningAction providerAction = CreateProviderAction(retrievedSigningSession);

            SigningSession closedSigningSession =
                WithStatus(retrievedSigningSession, SigningSessionStatus.Expired);

            SigningSession expectedSigningSession = closedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(signingReport);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.ExpireSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken))
                    .ReturnsAsync(closedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.ExpireSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldCancelSigningSessionOnRefreshIfProviderCancelledItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            var signingReport = new SigningReport { Status = SigningReportStatus.Cancelled, Signers = [] };
            SigningAction providerAction = CreateProviderAction(retrievedSigningSession);

            SigningSession closedSigningSession =
                WithStatus(retrievedSigningSession, SigningSessionStatus.Cancelled);

            SigningSession expectedSigningSession = closedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(signingReport);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CancelSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken))
                    .ReturnsAsync(closedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningReportAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.CancelSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task ShouldNotAskProviderOnRefreshIfSigningSessionIsClosedAsync(SigningSessionStatus closedStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            Guid inputTenantId = retrievedSigningSession.TenantId;
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            retrievedSigningSession.Status = closedStatus;
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
