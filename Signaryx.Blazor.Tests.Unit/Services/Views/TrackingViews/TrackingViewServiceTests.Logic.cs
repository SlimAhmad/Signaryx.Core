// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.TrackingViews;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.TrackingViews
{
    public partial class TrackingViewServiceTests
    {
        [Theory]
        [InlineData(null, SigningSessionStatus.InProgress, false)]
        [InlineData("DocuSeal", SigningSessionStatus.InProgress, true)]
        [InlineData("DocuSeal", SigningSessionStatus.Completed, false)]
        public async Task ShouldRetrieveTrackingViewAsync(
            string providerName,
            SigningSessionStatus status,
            bool isProviderAsked)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction, providerName, status);
            Document document = CreateDocument(signingSession);
            Participant firstSigner = CreateParticipant(order: 1, ParticipantStatus.Signed);
            AuditEvent createdEvent = CreateAuditEvent(AuditEventType.SessionCreated, participantId: null);
            AuditEvent signedEvent = CreateAuditEvent(AuditEventType.ParticipantSigned, firstSigner.Id);
            SetupSigningSession(signingSession, document, [firstSigner], [createdEvent, signedEvent]);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RefreshProviderSigningSessionAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken))
                        .ReturnsAsync(signingSession);

            var expectedTrackingView = new TrackingView
            {
                DocumentName = document.Name,
                ProviderName = providerName,
                ExpirationDate = signingSession.ExpirationDate,
                Status = status,

                Signers =
                [
                    new SignerTrackingView
                    {
                        Name = firstSigner.Name,
                        Email = firstSigner.Email,
                        Role = firstSigner.Role,
                        SigningOrder = 1,
                        Status = SignerTrackingStatus.Signed,
                        AnsweredDate = firstSigner.CompletedDate
                    }
                ],

                AuditEvents =
                [
                    CreateAuditEventView(createdEvent, "Agreement created"),
                    CreateAuditEventView(signedEvent, $"{firstSigner.Name} signed")
                ]
            };

            // when
            TrackingView actualTrackingView =
                await this.trackingViewService.RetrieveTrackingViewAsync(inputSigningAction, cancellationToken);

            // then
            actualTrackingView.Should().BeEquivalentTo(expectedTrackingView);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RefreshProviderSigningSessionAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken),
                        isProviderAsked ? Times.Once : Times.Never);

            VerifyTrackingViewIsRead(signingSession);
        }

        [Theory]
        [InlineData(SigningSessionStatus.Created, SignerTrackingStatus.Waiting, SignerTrackingStatus.Waiting)]
        [InlineData(SigningSessionStatus.InProgress, SignerTrackingStatus.Turn, SignerTrackingStatus.Waiting)]
        [InlineData(SigningSessionStatus.Expired, SignerTrackingStatus.Closed, SignerTrackingStatus.Closed)]
        public async Task ShouldFindStatusOfSignersAsync(
            SigningSessionStatus status,
            SignerTrackingStatus expectedNextStatus,
            SignerTrackingStatus expectedLastStatus)
        {
            // given
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction, status: status);

            SetupSigningSession(
                signingSession,
                CreateDocument(signingSession),
                participants:
                [
                    CreateParticipant(order: 3, ParticipantStatus.Pending),
                    CreateParticipant(order: 2, ParticipantStatus.Pending),
                    CreateParticipant(order: 1, ParticipantStatus.Declined)
                ],
                auditEvents: []);

            // when
            TrackingView actualTrackingView =
                await this.trackingViewService.RetrieveTrackingViewAsync(
                    inputSigningAction, TestContext.Current.CancellationToken);

            // then
            actualTrackingView.Signers.Select(signer => signer.Status).Should()
                .Equal(SignerTrackingStatus.Declined, expectedNextStatus, expectedLastStatus);

            VerifyTrackingViewIsRead(signingSession);
        }

        [Fact]
        public async Task ShouldRemindSignersAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            Participant remindedParticipant = CreateParticipant(order: 1, ParticipantStatus.Pending);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RemindSignersAsync(
                    inputSigningAction.TenantId, inputSigningAction.SigningSessionId, cancellationToken))
                        .ReturnsAsync([remindedParticipant]);

            // when
            List<string> actualNames =
                await this.trackingViewService.RemindSignersAsync(inputSigningAction, cancellationToken);

            // then
            actualNames.Should().Equal(remindedParticipant.Name);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RemindSignersAsync(
                    inputSigningAction.TenantId, inputSigningAction.SigningSessionId, cancellationToken),
                        Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("DocuSeal")]
        public async Task ShouldCancelAgreementAsync(string providerName)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningAction inputSigningAction = CreateSigningAction();
            SigningSession signingSession = CreateSigningSession(inputSigningAction, providerName);

            SigningSession cancelledSigningSession =
                CreateSigningSession(inputSigningAction, providerName, SigningSessionStatus.Cancelled);

            cancelledSigningSession.DocumentId = signingSession.DocumentId;
            SetupSigningSession(signingSession, CreateDocument(signingSession), participants: [], auditEvents: []);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CancelSigningSessionAsync(inputSigningAction, cancellationToken))
                    .ReturnsAsync(cancelledSigningSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CancelProviderSigningSessionAsync(inputSigningAction, cancellationToken))
                    .ReturnsAsync(cancelledSigningSession);

            // when
            TrackingView actualTrackingView =
                await this.trackingViewService.CancelAgreementAsync(inputSigningAction, cancellationToken);

            // then
            actualTrackingView.Status.Should().Be(SigningSessionStatus.Cancelled);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CancelSigningSessionAsync(inputSigningAction, cancellationToken),
                    providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CancelProviderSigningSessionAsync(inputSigningAction, cancellationToken),
                    providerName is null ? Times.Never : Times.Once);

            VerifyTrackingViewIsRead(signingSession);
        }

        private void SetupSigningSession(
            SigningSession signingSession,
            Document document,
            List<Participant> participants,
            List<AuditEvent> auditEvents)
        {
            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(signingSession.DocumentId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(document);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveParticipantsAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(participants);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(auditEvents);
        }

        private void VerifyTrackingViewIsRead(SigningSession signingSession)
        {
            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()),
                        Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(signingSession.DocumentId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveParticipantsAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()),
                        Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, It.IsAny<CancellationToken>()),
                        Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Participant CreateParticipant(int order, ParticipantStatus status)
        {
            return new Participant
            {
                Id = Guid.NewGuid(),
                Name = GetRandomString(),
                Email = GetRandomString(),
                Role = GetRandomString(),
                SigningOrder = order,
                Status = status,
                CompletedDate = status == ParticipantStatus.Pending ? null : DateTimeOffset.UtcNow
            };
        }

        private static AuditEvent CreateAuditEvent(AuditEventType type, Guid? participantId)
        {
            return new AuditEvent
            {
                ParticipantId = participantId,
                Type = type,
                ActorId = GetRandomString(),
                Detail = GetRandomString(),
                Hash = GetRandomString(),
                CreatedDate = DateTimeOffset.UtcNow
            };
        }

        private static AuditEventView CreateAuditEventView(AuditEvent auditEvent, string description)
        {
            return new AuditEventView
            {
                SequenceNumber = auditEvent.SequenceNumber,
                Description = description,
                ActorId = auditEvent.ActorId,
                Detail = auditEvent.Detail,
                Hash = auditEvent.Hash,
                CreatedDate = auditEvent.CreatedDate
            };
        }
    }
}
