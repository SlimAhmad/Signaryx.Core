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
        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.InProgress);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset.AddDays(1);
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            var completedParticipant = new Participant { Status = ParticipantStatus.Signed };
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            AuditEvent signAuditEvent =
                CreateAuditEvent(
                    retrievedSigningSession,
                    inputAction,
                    AuditEventType.ParticipantSigned,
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
                    inputAction.SigningSessionId, inputAction.ParticipantId.Value, ParticipantStatus.Signed, randomCancellationToken))
                    .ReturnsAsync(completedParticipant);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(signAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(signAuditEvent);

            this.participantProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.HaveAllParticipantsSignedAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(false);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.SignDocumentAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.CompleteParticipantAsync(
                    inputAction.SigningSessionId, inputAction.ParticipantId.Value, ParticipantStatus.Signed, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(signAuditEvent)), randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.HaveAllParticipantsSignedAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
