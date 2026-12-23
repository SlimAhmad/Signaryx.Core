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
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Theory]
        [InlineData(SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Declined)]
        public async Task ShouldDeclineDocumentAsync(SigningSessionStatus currentStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(currentStatus);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset.AddDays(1);
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            var completedParticipant = new Participant { Status = ParticipantStatus.Declined };
            SigningSession declinedSigningSession = retrievedSigningSession.DeepClone();
            declinedSigningSession.Status = SigningSessionStatus.Declined;
            SigningSession expectedSigningSession = declinedSigningSession.DeepClone();

            AuditEvent declineAuditEvent =
                CreateAuditEvent(
                    retrievedSigningSession,
                    inputAction,
                    AuditEventType.ParticipantDeclined,
                    inputAction.ParticipantId);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.participantProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.CompleteParticipantAsync(
                    inputAction.SigningSessionId,
                    inputAction.ParticipantId.Value,
                    ParticipantStatus.Declined,
                    randomCancellationToken))
                    .ReturnsAsync(completedParticipant);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(declineAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(declineAuditEvent);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Declined, randomCancellationToken))
                    .ReturnsAsync(declinedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.DeclineDocumentAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.CompleteParticipantAsync(
                    inputAction.SigningSessionId,
                    inputAction.ParticipantId.Value,
                    ParticipantStatus.Declined,
                    randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(declineAuditEvent)), randomCancellationToken),
                    Times.Once);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Declined, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Declined)]
        public async Task ShouldDeclineDocumentIfProviderReportsItAfterExpirationAsync(
            SigningSessionStatus currentStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(currentStatus);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset.AddDays(-1);
            retrievedSigningSession.ProviderName = GetRandomString();
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            inputAction.ProviderName = retrievedSigningSession.ProviderName;
            var completedParticipant = new Participant { Status = ParticipantStatus.Declined };
            SigningSession declinedSigningSession = retrievedSigningSession.DeepClone();
            declinedSigningSession.Status = SigningSessionStatus.Declined;
            SigningSession expectedSigningSession = declinedSigningSession.DeepClone();

            AuditEvent declineAuditEvent =
                CreateAuditEvent(
                    retrievedSigningSession,
                    inputAction,
                    AuditEventType.ParticipantDeclined,
                    inputAction.ParticipantId);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.participantProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.CompleteParticipantAsync(
                    inputAction.SigningSessionId,
                    inputAction.ParticipantId.Value,
                    ParticipantStatus.Declined,
                    randomCancellationToken))
                    .ReturnsAsync(completedParticipant);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(declineAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(declineAuditEvent);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Declined, randomCancellationToken))
                    .ReturnsAsync(declinedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.DeclineDocumentAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.CompleteParticipantAsync(
                    inputAction.SigningSessionId,
                    inputAction.ParticipantId.Value,
                    ParticipantStatus.Declined,
                    randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(declineAuditEvent)), randomCancellationToken),
                    Times.Once);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Declined, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
