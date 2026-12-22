// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
        public async Task ShouldStartSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.Created);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset.AddDays(1);
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            SigningSession startedSigningSession = retrievedSigningSession.DeepClone();
            startedSigningSession.Status = SigningSessionStatus.InProgress;
            SigningSession expectedSigningSession = startedSigningSession.DeepClone();

            List<AuditEvent> auditTrail =
                [new AuditEvent { Type = AuditEventType.SessionCreated }];

            AuditEvent startedAuditEvent =
                CreateAuditEvent(retrievedSigningSession, inputAction, AuditEventType.SessionStarted);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveAuditTrailAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(auditTrail);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.InProgress, randomCancellationToken))
                    .ReturnsAsync(startedSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(startedAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(startedAuditEvent);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.StartSigningSessionAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RetrieveAuditTrailAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.InProgress, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(startedAuditEvent)), randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
