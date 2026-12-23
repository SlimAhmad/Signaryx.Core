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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldExpireSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.InProgress);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset;
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            SigningSession expiredSigningSession = retrievedSigningSession.DeepClone();
            expiredSigningSession.Status = SigningSessionStatus.Expired;
            SigningSession expectedSigningSession = expiredSigningSession.DeepClone();

            AuditEvent expiredAuditEvent =
                CreateAuditEvent(retrievedSigningSession, inputAction, AuditEventType.SessionExpired);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Expired, randomCancellationToken))
                    .ReturnsAsync(expiredSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(expiredAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(expiredAuditEvent);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.ExpireSigningSessionAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.ChangeSigningSessionStatusAsync(
                    inputAction.SigningSessionId, SigningSessionStatus.Expired, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(expiredAuditEvent)), randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
