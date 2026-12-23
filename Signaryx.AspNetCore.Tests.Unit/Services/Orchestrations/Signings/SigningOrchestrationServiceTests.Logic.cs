// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant signer = CreateParticipant(signingOrder: 1);
            Document document = CreateDocument(signingSession);
            SetupSigning(signingSession, [signer, CreateParticipant(signingOrder: 2)], document);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.RetrieveSigningAsync(
                    CreateSigningAction(signingSession, signer), TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateExpectedSigning(signingSession, signer, document));
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(SigningSessionStatus.InProgress, null, ParticipantStatus.Pending, ParticipantStatus.Signed, true)]
        [InlineData(SigningSessionStatus.InProgress, null, ParticipantStatus.Pending, ParticipantStatus.Pending, false)]
        [InlineData(SigningSessionStatus.InProgress, null, ParticipantStatus.Signed, ParticipantStatus.Signed, false)]
        [InlineData(
            SigningSessionStatus.InProgress, "Some vendor", ParticipantStatus.Pending, ParticipantStatus.Signed, false)]
        [InlineData(SigningSessionStatus.Expired, null, ParticipantStatus.Pending, ParticipantStatus.Signed, false)]
        [InlineData(SigningSessionStatus.Created, null, ParticipantStatus.Pending, ParticipantStatus.Signed, false)]
        public async Task ShouldSayWhetherItIsTheTurnOfTheSignerAsync(
            SigningSessionStatus sessionStatus,
            string providerName,
            ParticipantStatus signerStatus,
            ParticipantStatus earlierStatus,
            bool expectedIsTurn)
        {
            // given
            SigningSession signingSession = CreateSigningSession(sessionStatus, providerName);
            Participant earlierParticipant = CreateParticipant(signingOrder: 1, earlierStatus);
            Participant signer = CreateParticipant(signingOrder: 2, signerStatus);
            SetupSigning(signingSession, [earlierParticipant, signer], CreateDocument(signingSession));

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.RetrieveSigningAsync(
                    CreateSigningAction(signingSession, signer), TestToken);

            // then
            actualSigning.IsTurn.Should().Be(expectedIsTurn);
        }

        [Theory]
        [InlineData(SigningSessionStatus.InProgress, null)]
        [InlineData(SigningSessionStatus.Completed, null)]
        [InlineData(SigningSessionStatus.Completed, "DocuSeal")]
        public async Task ShouldRetrieveSigningDocumentAsync(SigningSessionStatus status, string providerName)
        {
            // given
            SigningSession signingSession = CreateSigningSession(status, providerName);
            Participant signer = CreateParticipant(signingOrder: 1);
            Document document = CreateDocument(signingSession);
            Document signedDocument = CreateDocument(signingSession);
            Document providerDocument = CreateDocument(signingSession);
            SetupSigning(signingSession, [signer], document);

            this.documentServiceMock.Setup(service =>
                service.AddSignedDocumentAsync(signingSession.TenantId, signingSession.Id, TestToken))
                    .ReturnsAsync(signedDocument);

            this.documentServiceMock.Setup(service =>
                service.AddProviderSignedDocumentAsync(signingSession.TenantId, signingSession.Id, TestToken))
                    .ReturnsAsync(providerDocument);

            Document expectedDocument = (status, providerName) switch
            {
                (SigningSessionStatus.InProgress, _) => document,
                (_, null) => signedDocument,
                _ => providerDocument
            };

            var expectedContent = new MemoryStream();

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentContentAsync(expectedDocument, TestToken))
                    .ReturnsAsync(expectedContent);

            // when
            SigningDocument actualDocument =
                await this.signingOrchestrationService.RetrieveSigningDocumentAsync(
                    CreateSigningAction(signingSession, signer), TestToken);

            // then
            actualDocument.Name.Should().Be(expectedDocument.Name);
            actualDocument.ContentType.Should().Be(expectedDocument.ContentType);
            actualDocument.Content.Should().BeSameAs(expectedContent);
        }

        [Fact]
        public async Task ShouldAddSigningCodeAsync()
        {
            // given
            var signingAction = new SigningAction();
            DateTimeOffset expectedExpirationDate = DateTimeOffset.UtcNow;

            this.signingCodeServiceMock.Setup(service =>
                service.AddSigningCodeAsync(signingAction, TestToken))
                    .ReturnsAsync(expectedExpirationDate);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingOrchestrationService.AddSigningCodeAsync(signingAction, TestToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);
        }

        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant signer = CreateParticipant(signingOrder: 1);
            Document document = CreateDocument(signingSession);
            SigningAction signingAction = CreateSigningAction(signingSession, signer);
            SetupSigning(signingSession, [signer], document);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.ConfirmSigningCodeAsync(signingAction, "123456", TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateExpectedSigning(signingSession, signer, document));

            this.signingCodeServiceMock.Verify(service =>
                service.ConfirmSigningCodeAsync(signingAction, "123456", TestToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant signer = CreateParticipant(signingOrder: 1);
            Document document = CreateDocument(signingSession);
            SigningAction signingAction = CreateSigningAction(signingSession, signer);
            byte[] signatureImage = Guid.NewGuid().ToByteArray();
            SetupSigning(signingSession, [signer], document);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.SignDocumentAsync(signingAction, signatureImage, TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateExpectedSigning(signingSession, signer, document));

            this.signingSessionServiceMock.Verify(service =>
                service.SignDocumentAsync(signingAction, signatureImage, TestToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldDeclineDocumentAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant signer = CreateParticipant(signingOrder: 1);
            Document document = CreateDocument(signingSession);
            SigningAction signingAction = CreateSigningAction(signingSession, signer);
            SetupSigning(signingSession, [signer], document);

            // when
            Signing actualSigning =
                await this.signingOrchestrationService.DeclineDocumentAsync(signingAction, TestToken);

            // then
            actualSigning.Should().BeEquivalentTo(CreateExpectedSigning(signingSession, signer, document));

            this.signingSessionServiceMock.Verify(service =>
                service.DeclineDocumentAsync(signingAction, TestToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldProcessSigningWebhookAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            var signingWebhook = new SigningWebhook();
            SigningSession expectedSigningSession = CreateSigningSession();

            this.signingSessionServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken))
                    .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingOrchestrationService.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);
        }

        private static Signing CreateExpectedSigning(
            SigningSession signingSession,
            Participant signer,
            Document document)
        {
            return new Signing
            {
                SigningSessionId = signingSession.Id,
                DocumentName = document.Name,
                DocumentContentType = document.ContentType,
                Status = signingSession.Status,
                ExpirationDate = signingSession.ExpirationDate,
                ProviderName = signingSession.ProviderName,
                SignerName = signer.Name,
                SignerStatus = signer.Status,
                IsTurn = true,
                RequiresCode = signer.RequiresCode,
                ConfirmedDate = signer.ConfirmedDate,

                Fields =
                [
                    new SigningField
                    {
                        PageNumber = signer.SigningOrder,
                        Left = 0.1 * signer.SigningOrder,
                        Top = 0.5,
                        Width = 0.3,
                        Height = 0.06
                    }
                ]
            };
        }

        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant signer = CreateParticipant(signingOrder: 1);
            var expectedSigningPage = new Uri("https://example.com/s/some-page");

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningPageAsync(
                    signingSession.TenantId, signingSession.Id, signer.Id, TestToken))
                        .ReturnsAsync(expectedSigningPage);

            // when
            Uri actualSigningPage =
                await this.signingOrchestrationService.RetrieveSigningPageAsync(
                    CreateSigningAction(signingSession, signer), TestToken);

            // then
            actualSigningPage.Should().BeSameAs(expectedSigningPage);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
