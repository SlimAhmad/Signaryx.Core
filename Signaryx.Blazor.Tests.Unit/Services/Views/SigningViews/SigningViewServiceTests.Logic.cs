// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SigningViews;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        [Theory]
        [InlineData(SigningSessionStatus.Created, null, ParticipantStatus.Pending, SigningViewState.Waiting)]
        [InlineData(SigningSessionStatus.InProgress, null, ParticipantStatus.Pending, SigningViewState.Signing)]
        [InlineData(SigningSessionStatus.InProgress, null, ParticipantStatus.Signed, SigningViewState.Signed)]
        [InlineData(SigningSessionStatus.InProgress, null, ParticipantStatus.Declined, SigningViewState.Declined)]
        [InlineData(
            SigningSessionStatus.InProgress,
            "DocuSeal",
            ParticipantStatus.Pending,
            SigningViewState.SigningWithProvider)]
        [InlineData(SigningSessionStatus.Completed, null, ParticipantStatus.Signed, SigningViewState.Completed)]
        [InlineData(SigningSessionStatus.Declined, null, ParticipantStatus.Pending, SigningViewState.Declined)]
        [InlineData(SigningSessionStatus.Expired, null, ParticipantStatus.Pending, SigningViewState.Expired)]
        [InlineData(SigningSessionStatus.Cancelled, null, ParticipantStatus.Pending, SigningViewState.Cancelled)]
        public async Task ShouldRetrieveSigningViewAsync(
            SigningSessionStatus sessionStatus,
            string providerName,
            ParticipantStatus signerStatus,
            SigningViewState expectedState)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction, providerName, sessionStatus);
            Document document = CreateDocument(signingSession);
            Participant signer = CreateParticipant(inputSigningAction.ParticipantId.Value, order: 1, signerStatus);
            Participant otherSigner = CreateParticipant(Guid.NewGuid(), order: 2);
            SignatureField signatureField = CreateSignatureField(signer);

            var expectedSigningView = new SigningView
            {
                DocumentName = document.Name,
                SignerName = signer.Name,
                SignerEmail = signer.Email,
                ProviderName = providerName,
                ExpirationDate = signingSession.ExpirationDate,
                HasDocument = sessionStatus is SigningSessionStatus.InProgress or SigningSessionStatus.Completed,
                State = expectedState,

                Fields =
                [
                    new SigningFieldView
                    {
                        PageNumber = signatureField.PageNumber,
                        Left = signatureField.Left,
                        Top = signatureField.Top,
                        Width = signatureField.Width,
                        Height = signatureField.Height
                    }
                ]
            };

            SetupSigningSession(
                signingSession,
                document,
                participants: [otherSigner, signer],
                signatureFields: [CreateSignatureField(otherSigner), signatureField]);

            // when
            SigningView actualSigningView =
                await this.signingViewService.RetrieveSigningViewAsync(inputSigningAction, cancellationToken);

            // then
            actualSigningView.Should().BeEquivalentTo(expectedSigningView);
            VerifySigningViewIsRead(signingSession);
        }

        [Theory]
        [InlineData(ParticipantStatus.Pending, false, false, SigningViewState.Waiting)]
        [InlineData(ParticipantStatus.Pending, true, false, SigningViewState.Waiting)]
        [InlineData(ParticipantStatus.Signed, true, false, SigningViewState.ConfirmingCode)]
        [InlineData(ParticipantStatus.Signed, true, true, SigningViewState.Signing)]
        [InlineData(ParticipantStatus.Signed, false, false, SigningViewState.Signing)]
        public async Task ShouldFindTurnOfSignerAsync(
            ParticipantStatus earlierStatus,
            bool requiresCode,
            bool hasConfirmedCode,
            SigningViewState expectedState)
        {
            // given
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction);
            Participant signer = CreateParticipant(inputSigningAction.ParticipantId.Value, order: 2);
            signer.RequiresCode = requiresCode;
            signer.ConfirmedDate = hasConfirmedCode ? DateTimeOffset.UtcNow : null;

            SetupSigningSession(
                signingSession,
                CreateDocument(signingSession),
                participants:
                [
                    CreateParticipant(Guid.NewGuid(), order: 1, earlierStatus),
                    signer,
                    CreateParticipant(Guid.NewGuid(), order: 3)
                ],
                signatureFields: []);

            // when
            SigningView actualSigningView =
                await this.signingViewService.RetrieveSigningViewAsync(
                    inputSigningAction, TestContext.Current.CancellationToken);

            // then
            actualSigningView.State.Should().Be(expectedState);
            actualSigningView.RequiresCode.Should().Be(requiresCode);
            VerifySigningViewIsRead(signingSession);
        }

        [Theory]
        [InlineData(null, SigningSessionStatus.InProgress, false)]
        [InlineData("DocuSeal", SigningSessionStatus.InProgress, true)]
        [InlineData("DocuSeal", SigningSessionStatus.Completed, false)]
        public async Task ShouldAskProviderForNewsOnlyWhilePeopleSignAsync(
            string providerName,
            SigningSessionStatus status,
            bool isProviderAsked)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction, providerName, status);
            SetupSigningSession(inputSigningAction, signingSession);

            // when
            SigningView actualSigningView =
                await this.signingViewService.RefreshSigningViewAsync(inputSigningAction, cancellationToken);

            // then
            actualSigningView.ProviderName.Should().Be(providerName);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RefreshProviderSigningSessionAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken),
                        isProviderAsked ? Times.Once : Times.Never);

            VerifySigningViewIsRead(signingSession, sessionReads: 2);
        }

        [Fact]
        public async Task ShouldRetrieveContentOfDocumentToSignAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction);
            Document document = SetupSigningSession(inputSigningAction, signingSession);
            byte[] expectedContent = Guid.NewGuid().ToByteArray();
            SetupContent(document, expectedContent);

            // when
            byte[] actualContent =
                await this.signingViewService.RetrieveDocumentContentAsync(inputSigningAction, cancellationToken);

            // then
            actualContent.Should().Equal(expectedContent);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSignedDocumentAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("DocuSeal")]
        public async Task ShouldRetrieveContentOfSignedDocumentIfEveryoneSignedAsync(string providerName)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();

            SigningSession signingSession =
                CreateSigningSession(inputSigningAction, providerName, SigningSessionStatus.Completed);

            SetupSigningSession(inputSigningAction, signingSession);
            Document signedDocument = CreateDocument(signingSession);
            byte[] expectedContent = Guid.NewGuid().ToByteArray();
            SetupContent(signedDocument, expectedContent);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateSignedDocumentAsync(signingSession.TenantId, signingSession.Id, cancellationToken))
                    .ReturnsAsync(signedDocument);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateProviderSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken))
                        .ReturnsAsync(signedDocument);

            // when
            byte[] actualContent =
                await this.signingViewService.RetrieveDocumentContentAsync(inputSigningAction, cancellationToken);

            // then
            actualContent.Should().Equal(expectedContent);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSignedDocumentAsync(signingSession.TenantId, signingSession.Id, cancellationToken),
                    providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateProviderSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken),
                        providerName is null ? Times.Never : Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            var expectedPage = new Uri("https://signing.example/s/abc");

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    inputSigningAction.TenantId,
                    inputSigningAction.SigningSessionId,
                    inputSigningAction.ParticipantId.Value,
                    cancellationToken))
                        .ReturnsAsync(expectedPage);

            // when
            Uri actualPage =
                await this.signingViewService.RetrieveSigningPageAsync(inputSigningAction, cancellationToken);

            // then
            actualPage.Should().Be(expectedPage);
            this.signaryxBrokerMock.VerifyAll();
            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSendCodeAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            DateTimeOffset expectedExpirationDate = DateTimeOffset.UtcNow;

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(inputSigningAction, cancellationToken))
                    .ReturnsAsync(expectedExpirationDate);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingViewService.SendCodeAsync(inputSigningAction, cancellationToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(inputSigningAction, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldConfirmCodeAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction);
            SetupSigningSession(inputSigningAction, signingSession);
            string expectedCode = GetRandomString().Trim();

            // when
            SigningView actualSigningView = await this.signingViewService.ConfirmCodeAsync(
                inputSigningAction, code: $" {expectedCode} ", cancellationToken);

            // then
            actualSigningView.State.Should().Be(SigningViewState.Signing);

            this.signaryxBrokerMock.Verify(broker =>
                broker.ConfirmSigningCodeAsync(inputSigningAction, expectedCode, cancellationToken),
                    Times.Once);

            VerifySigningViewIsRead(signingSession);
        }

        [Fact]
        public async Task ShouldSignAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            byte[] inputSignatureImage = Guid.NewGuid().ToByteArray();

            SigningSession signingSession = CreateSigningSession(
                inputSigningAction, status: SigningSessionStatus.Completed);

            SetupSigningSession(inputSigningAction, signingSession);

            // when
            SigningView actualSigningView = await this.signingViewService.SignAsync(
                inputSigningAction, inputSignatureImage, cancellationToken);

            // then
            actualSigningView.State.Should().Be(SigningViewState.Completed);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SignDocumentAsync(inputSigningAction, inputSignatureImage, cancellationToken),
                    Times.Once);

            VerifySigningViewIsRead(signingSession);
        }

        [Fact]
        public async Task ShouldDeclineAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();

            SigningSession signingSession = CreateSigningSession(
                inputSigningAction, status: SigningSessionStatus.Declined);

            SetupSigningSession(inputSigningAction, signingSession);

            // when
            SigningView actualSigningView =
                await this.signingViewService.DeclineAsync(inputSigningAction, cancellationToken);

            // then
            actualSigningView.State.Should().Be(SigningViewState.Declined);

            this.signaryxBrokerMock.Verify(broker =>
                broker.DeclineDocumentAsync(inputSigningAction, cancellationToken),
                    Times.Once);

            VerifySigningViewIsRead(signingSession);
        }

        private Document SetupSigningSession(SigningAction signingAction, SigningSession signingSession)
        {
            Document document = CreateDocument(signingSession);

            SetupSigningSession(
                signingSession,
                document,
                participants: [CreateParticipant(signingAction.ParticipantId.Value, order: 1)],
                signatureFields: []);

            return document;
        }

        private void SetupSigningSession(
            SigningSession signingSession,
            Document document,
            List<Participant> participants,
            List<SignatureField> signatureFields)
        {
            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveParticipantsAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(participants);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(signingSession.DocumentId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(document);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSignatureFieldsAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(signatureFields);
        }

        private void SetupContent(Document document, byte[] content)
        {
            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(document, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new MemoryStream(content));
        }

        private void VerifySigningViewIsRead(SigningSession signingSession, int sessionReads = 1)
        {
            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()),
                        Times.Exactly(sessionReads));

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveParticipantsAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()),
                        Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(signingSession.DocumentId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSignatureFieldsAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()),
                        Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Participant CreateParticipant(
            Guid participantId,
            int order,
            ParticipantStatus status = ParticipantStatus.Pending)
        {
            return new Participant
            {
                Id = participantId,
                Name = GetRandomString(),
                Email = GetRandomString(),
                SigningOrder = order,
                Status = status
            };
        }

        private static SignatureField CreateSignatureField(Participant participant)
        {
            return new SignatureField
            {
                ParticipantId = participant.Id,
                PageNumber = participant.SigningOrder,
                Left = 0.1,
                Top = 0.2,
                Width = 0.3,
                Height = 0.06
            };
        }
    }
}
