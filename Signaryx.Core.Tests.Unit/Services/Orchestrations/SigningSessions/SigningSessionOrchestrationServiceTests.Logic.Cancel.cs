// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldCancelSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.InProgress);

            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            SigningSession cancelledSigningSession = retrievedSigningSession.DeepClone();
            cancelledSigningSession.Status = SigningSessionStatus.Cancelled;
            SigningSession expectedSigningSession = cancelledSigningSession.DeepClone();

            AuditEvent cancelledAuditEvent =
                CreateAuditEvent(retrievedSigningSession, inputAction, AuditEventType.SessionCancelled);

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Cancelled, randomCancellationToken))
                    .ReturnsAsync(cancelledSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(cancelledAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(cancelledAuditEvent);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.CancelSigningSessionAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Cancelled, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(cancelledAuditEvent)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
