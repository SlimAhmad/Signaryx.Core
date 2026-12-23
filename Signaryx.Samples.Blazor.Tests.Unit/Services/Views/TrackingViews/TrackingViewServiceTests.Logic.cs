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
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.TrackingViews
{
    public partial class TrackingViewServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("DocuSeal")]
        public async Task ShouldRetrieveTrackingViewAsync(string providerName)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AgreementView inputAgreementView = CreateAgreementView(providerName);
            SignerView firstSigner = inputAgreementView.Signers.First();
            SigningSession signingSession = CreateSession(inputAgreementView, SigningSessionStatus.InProgress);

            List<AuditEvent> auditEvents =
            [
                CreateAuditEvent(AuditEventType.SessionCreated, participantId: null),
                CreateAuditEvent(AuditEventType.ParticipantSigned, firstSigner.Id)
            ];

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                        .ReturnsAsync(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RefreshProviderSigningSessionAsync(
                    SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                        .ReturnsAsync(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveAuditTrailAsync(SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                    .ReturnsAsync(auditEvents);

            // when
            TrackingView actualTrackingView =
                await this.trackingViewService.RetrieveTrackingViewAsync(inputAgreementView, cancellationToken);

            // then
            actualTrackingView.Status.Should().Be(SigningSessionStatus.InProgress);

            actualTrackingView.Signers.Select(signer => signer.Status).Should()
                .Equal(SignerTrackingStatus.Signed, SignerTrackingStatus.Turn);

            actualTrackingView.Signers.First().AnsweredDate.Should().Be(auditEvents.Last().CreatedDate);

            actualTrackingView.AuditEvents.Select(auditEvent => auditEvent.Description).Should()
                .Equal("Agreement created", $"{firstSigner.Name} signed");

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    SampleTenant.Id, inputAgreementView.Id, cancellationToken),
                        providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RefreshProviderSigningSessionAsync(
                    SampleTenant.Id, inputAgreementView.Id, cancellationToken),
                        providerName is null ? Times.Never : Times.Once);

            VerifyAuditTrailIsRetrieved(inputAgreementView, cancellationToken);
        }

        [Fact]
        public async Task ShouldRemindSignersAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AgreementView inputAgreementView = CreateAgreementView();
            var remindedParticipant = new Participant();
            remindedParticipant.Name = GetRandomString();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RemindSignersAsync(SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                    .ReturnsAsync([remindedParticipant]);

            // when
            List<string> actualNames =
                await this.trackingViewService.RemindSignersAsync(inputAgreementView, cancellationToken);

            // then
            actualNames.Should().Equal(remindedParticipant.Name);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RemindSignersAsync(SampleTenant.Id, inputAgreementView.Id, cancellationToken),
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
            AgreementView inputAgreementView = CreateAgreementView(providerName);
            SigningSession signingSession = CreateSession(inputAgreementView, SigningSessionStatus.Cancelled);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CancelSigningSessionAsync(It.IsAny<SigningAction>(), cancellationToken))
                    .ReturnsAsync(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.CancelProviderSigningSessionAsync(It.IsAny<SigningAction>(), cancellationToken))
                    .ReturnsAsync(signingSession);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveAuditTrailAsync(SampleTenant.Id, inputAgreementView.Id, cancellationToken))
                    .ReturnsAsync([]);

            // when
            TrackingView actualTrackingView =
                await this.trackingViewService.CancelAgreementAsync(inputAgreementView, cancellationToken);

            // then
            actualTrackingView.Status.Should().Be(SigningSessionStatus.Cancelled);

            actualTrackingView.Signers.Should().OnlyContain(signer =>
                signer.Status == SignerTrackingStatus.Closed);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CancelSigningSessionAsync(
                    It.Is<SigningAction>(action => action.SigningSessionId == inputAgreementView.Id),
                    cancellationToken),
                        providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CancelProviderSigningSessionAsync(
                    It.Is<SigningAction>(action => action.SigningSessionId == inputAgreementView.Id),
                    cancellationToken),
                        providerName is null ? Times.Never : Times.Once);

            VerifyAuditTrailIsRetrieved(inputAgreementView, cancellationToken);
        }

        private void VerifyAuditTrailIsRetrieved(
            AgreementView agreementView,
            CancellationToken cancellationToken)
        {
            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveAuditTrailAsync(SampleTenant.Id, agreementView.Id, cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static SigningSession CreateSession(AgreementView agreementView, SigningSessionStatus status)
        {
            return new SigningSession
            {
                Id = agreementView.Id,
                Status = status
            };
        }

        private static AuditEvent CreateAuditEvent(AuditEventType type, Guid? participantId)
        {
            return new AuditEvent
            {
                ParticipantId = participantId,
                Type = type,
                Hash = GetRandomString(),
                CreatedDate = DateTimeOffset.UtcNow
            };
        }
    }
}
