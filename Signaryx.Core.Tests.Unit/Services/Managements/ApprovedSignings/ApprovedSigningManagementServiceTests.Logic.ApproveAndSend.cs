// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.ApprovedSignings
{
    public partial class ApprovedSigningManagementServiceTests
    {
        [Fact]
        public async Task ShouldApproveAndSendDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning inputApprovedSigning = CreateRandomApprovedSigning();
            SigningSession inputSigningSession = inputApprovedSigning.SigningSession;
            Document stampedDocument = CreateRandom<Document>();
            SigningSession createdSigningSession = inputSigningSession.DeepClone();
            SigningSession startedSigningSession = CreateRandom<SigningSession>();
            SigningSession expectedSigningSession = startedSigningSession.DeepClone();

            var expectedSigningAction = new SigningAction
            {
                TenantId = inputSigningSession.TenantId,
                SigningSessionId = inputSigningSession.Id,
                ActorId = inputSigningSession.CreatedBy
            };

            var sequence = new MockSequence();

            this.approvalCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.ApproveDocumentAsync(
                    inputApprovedSigning.Approval,
                    inputApprovedSigning.Stamp,
                    inputSigningSession.DocumentId,
                    randomCancellationToken))
                        .ReturnsAsync(stampedDocument);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.CreateSigningSessionAsync(
                    It.Is<SigningSession>(signingSession =>
                        signingSession == inputSigningSession
                            && signingSession.DocumentHash == stampedDocument.Hash),
                    inputApprovedSigning.Participants,
                    inputApprovedSigning.SignatureFields,
                    randomCancellationToken))
                        .ReturnsAsync(createdSigningSession);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.StartSigningSessionAsync(
                    It.Is(SameSigningActionAs(expectedSigningAction)), randomCancellationToken))
                        .ReturnsAsync(startedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    inputApprovedSigning, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    inputApprovedSigning.Approval,
                    inputApprovedSigning.Stamp,
                    inputSigningSession.DocumentId,
                    randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.CreateSigningSessionAsync(
                    inputSigningSession,
                    inputApprovedSigning.Participants,
                    inputApprovedSigning.SignatureFields,
                    randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.StartSigningSessionAsync(
                    It.Is(SameSigningActionAs(expectedSigningAction)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldApproveAndSendDocumentThroughProviderAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ApprovedSigning inputApprovedSigning = CreateRandomApprovedSigning(providerName: GetRandomString());
            SigningSession inputSigningSession = inputApprovedSigning.SigningSession;
            Document stampedDocument = CreateRandom<Document>();
            SigningSession createdSigningSession = inputSigningSession.DeepClone();
            SigningSession startedSigningSession = CreateRandom<SigningSession>();
            SigningSession expectedSigningSession = startedSigningSession.DeepClone();

            var expectedSigningAction = new SigningAction
            {
                TenantId = inputSigningSession.TenantId,
                SigningSessionId = inputSigningSession.Id,
                ActorId = inputSigningSession.CreatedBy
            };

            var sequence = new MockSequence();

            this.approvalCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.ApproveDocumentAsync(
                    inputApprovedSigning.Approval,
                    inputApprovedSigning.Stamp,
                    inputSigningSession.DocumentId,
                    randomCancellationToken))
                        .ReturnsAsync(stampedDocument);

            this.signingRequestCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.CreateSigningSessionAsync(
                    It.Is<SigningSession>(signingSession =>
                        signingSession == inputSigningSession
                            && signingSession.DocumentHash == stampedDocument.Hash),
                    inputApprovedSigning.Participants,
                    inputApprovedSigning.SignatureFields,
                    randomCancellationToken))
                        .ReturnsAsync(createdSigningSession);

            this.providerSigningCoordinationServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningSessionAsync(
                    It.Is(SameSigningActionAs(expectedSigningAction)), randomCancellationToken))
                        .ReturnsAsync(startedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.approvedSigningManagementService.ApproveAndSendDocumentAsync(
                    inputApprovedSigning, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.approvalCoordinationServiceMock.Verify(service =>
                service.ApproveDocumentAsync(
                    inputApprovedSigning.Approval,
                    inputApprovedSigning.Stamp,
                    inputSigningSession.DocumentId,
                    randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.CreateSigningSessionAsync(
                    inputSigningSession,
                    inputApprovedSigning.Participants,
                    inputApprovedSigning.SignatureFields,
                    randomCancellationToken),
                        Times.Once);

            this.providerSigningCoordinationServiceMock.Verify(service =>
                service.SendSigningSessionAsync(
                    It.Is(SameSigningActionAs(expectedSigningAction)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
