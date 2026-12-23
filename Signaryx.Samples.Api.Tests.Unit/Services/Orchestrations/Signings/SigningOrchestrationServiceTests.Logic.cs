// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldSubmitSigningAsync()
        {
            // given
            SigningSubmission signingSubmission = CreateSigningSubmission();
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;
            Guid documentId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            Guid firstParticipantId = Guid.NewGuid();
            Guid secondParticipantId = Guid.NewGuid();
            SigningSession sentSigningSession = CreateSigningSession(SigningSessionStatus.InProgress);
            Document addedDocument = null;
            SigningSession addedSigningSession = null;
            List<Participant> addedParticipants = null;
            List<SignatureField> addedSignatureFields = null;
            var callOrder = new List<string>();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);

            this.identifierBrokerMock.SetupSequence(broker =>
                broker.GetIdentifierAsync())
                    .ReturnsAsync(documentId)
                    .ReturnsAsync(signingSessionId)
                    .ReturnsAsync(firstParticipantId)
                    .ReturnsAsync(Guid.NewGuid())
                    .ReturnsAsync(secondParticipantId)
                    .ReturnsAsync(Guid.NewGuid());

            this.documentServiceMock.Setup(service =>
                service.AddDocumentAsync(It.IsAny<Document>(), signingSubmission.Content, TestToken))
                    .Callback((Document document, Stream _, CancellationToken _) =>
                    {
                        callOrder.Add("Document");
                        addedDocument = document;
                        document.Hash = "hash";
                    })
                    .ReturnsAsync((Document document, Stream _, CancellationToken _) => document);

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(
                    It.IsAny<SigningSession>(),
                    It.IsAny<List<Participant>>(),
                    It.IsAny<List<SignatureField>>(),
                    TestToken))
                        .Callback((
                            SigningSession signingSession,
                            List<Participant> participants,
                            List<SignatureField> signatureFields,
                            CancellationToken _) =>
                        {
                            callOrder.Add("Session");
                            addedSigningSession = signingSession;
                            addedParticipants = participants;
                            addedSignatureFields = signatureFields;
                        })
                        .ReturnsAsync((
                            SigningSession signingSession,
                            List<Participant> _,
                            List<SignatureField> _,
                            CancellationToken _) => signingSession);

            this.signingSessionServiceMock.Setup(service =>
                service.SendSigningSessionAsync(
                    It.Is<SigningAction>(signingAction =>
                        signingAction.TenantId == signingSubmission.TenantId
                            && signingAction.SigningSessionId == signingSessionId
                            && signingAction.ActorId == signingSubmission.ActorId),
                    TestToken))
                        .Callback(() => callOrder.Add("Send"))
                        .ReturnsAsync(sentSigningSession);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.SubmitSigningAsync(signingSubmission, TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateSigning(sentSigningSession));
            callOrder.Should().Equal("Document", "Session", "Send");
            addedDocument.Id.Should().Be(documentId);
            addedDocument.OriginalDocumentId.Should().Be(documentId);
            addedDocument.TenantId.Should().Be(signingSubmission.TenantId);
            addedDocument.Name.Should().Be(signingSubmission.DocumentName);
            addedSigningSession.Id.Should().Be(signingSessionId);
            addedSigningSession.DocumentId.Should().Be(documentId);
            addedSigningSession.DocumentHash.Should().Be("hash");
            addedSigningSession.ProviderName.Should().Be("DocuSeal");
            addedSigningSession.ExpirationDate.Should().Be(currentDate.AddDays(7));

            addedParticipants.Select(participant =>
                (participant.Id, participant.Name, participant.Email, participant.SigningOrder)).Should().Equal(
                    (firstParticipantId, "First", "first@example.com", 1),
                    (secondParticipantId, "Second", "second@example.com", 2));

            addedSignatureFields.Select(signatureField =>
                (signatureField.ParticipantId, signatureField.PageNumber, signatureField.Left)).Should().Equal(
                    (firstParticipantId, 1, 0.1),
                    (secondParticipantId, 2, 0.5));

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningByIdAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            SigningSession signingSession = CreateSigningSession(SigningSessionStatus.InProgress);
            Guid signingId = signingSession.Id;

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(tenantId, signingId, TestToken))
                    .ReturnsAsync(signingSession);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.RetrieveSigningByIdAsync(tenantId, signingId, TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateSigning(signingSession));

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(tenantId, signingId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRefreshSigningByIdAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            SigningSession signingSession = CreateSigningSession(SigningSessionStatus.InProgress);
            Guid signingId = signingSession.Id;

            this.signingSessionServiceMock.Setup(service =>
                service.RefreshSigningSessionAsync(tenantId, signingId, TestToken))
                    .ReturnsAsync(signingSession);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.RefreshSigningByIdAsync(tenantId, signingId, TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateSigning(signingSession));

            this.signingSessionServiceMock.Verify(service =>
                service.RefreshSigningSessionAsync(tenantId, signingId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSignedDocumentAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingId = Guid.NewGuid();
            var document = new Document { Name = "Offer letter.pdf", ContentType = "application/pdf" };
            var content = new MemoryStream();

            this.documentServiceMock.Setup(service =>
                service.AddSignedDocumentAsync(tenantId, signingId, TestToken))
                    .ReturnsAsync(document);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentContentAsync(document, TestToken))
                    .ReturnsAsync(content);

            // when
            SignedDocument actualSignedDocument =
                await this.signingOrchestrationService.RetrieveSignedDocumentAsync(tenantId, signingId, TestToken);

            // then
            actualSignedDocument.Name.Should().Be(document.Name);
            actualSignedDocument.ContentType.Should().Be(document.ContentType);
            actualSignedDocument.Content.Should().BeSameAs(content);

            this.documentServiceMock.Verify(service =>
                service.AddSignedDocumentAsync(tenantId, signingId, TestToken),
                    Times.Once);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(document, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldProcessSigningWebhookAsync(bool isKnown)
        {
            // given
            Guid tenantId = Guid.NewGuid();
            var signingWebhook = new SigningWebhook();
            SigningSession signingSession = isKnown ? CreateSigningSession(SigningSessionStatus.Completed) : null;
            Signing expectedSigning = isKnown ? CreateSigning(signingSession) : null;

            this.signingSessionServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken))
                    .ReturnsAsync(signingSession);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.ProcessSigningWebhookAsync(
                    tenantId, signingWebhook, TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(expectedSigning);

            this.signingSessionServiceMock.Verify(service =>
                service.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
