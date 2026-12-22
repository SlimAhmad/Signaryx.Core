// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldCreateSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession inputSigningSession = CreateRandomSigningSession();
            List<Participant> inputParticipants = CreateRandomParticipants(inputSigningSession);
            SigningSession ensuredSigningSession = inputSigningSession.DeepClone();
            SigningSession expectedSigningSession = ensuredSigningSession.DeepClone();

            var createdAuditEvent = new AuditEvent
            {
                TenantId = inputSigningSession.TenantId,
                SigningSessionId = inputSigningSession.Id,
                Type = AuditEventType.SessionCreated,
                ActorId = inputSigningSession.CreatedBy,
                DocumentHash = inputSigningSession.DocumentHash
            };

            List<AuditEvent> auditTrail = [];

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureSigningSessionAsync(inputSigningSession, randomCancellationToken))
                    .ReturnsAsync(ensuredSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveAuditTrailAsync(inputSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(auditTrail);

            this.participantProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureParticipantsAsync(
                    inputSigningSession.Id, inputParticipants, randomCancellationToken))
                    .ReturnsAsync(inputParticipants);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(createdAuditEvent)), randomCancellationToken))
                    .ReturnsAsync(createdAuditEvent);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.EnsureSigningSessionAsync(inputSigningSession, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RetrieveAuditTrailAsync(inputSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.participantProcessingServiceMock.Verify(service =>
                service.EnsureParticipantsAsync(
                    inputSigningSession.Id, inputParticipants, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RecordAuditEventAsync(
                    It.Is(SameAuditEventAs(createdAuditEvent)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnSigningSessionOnCreateIfAlreadyCreatedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession inputSigningSession = CreateRandomSigningSession();
            List<Participant> inputParticipants = CreateRandomParticipants(inputSigningSession);
            SigningSession ensuredSigningSession = inputSigningSession.DeepClone();
            SigningSession expectedSigningSession = ensuredSigningSession.DeepClone();

            List<AuditEvent> auditTrail =
                [new AuditEvent { Type = AuditEventType.SessionCreated }];

            var sequence = new MockSequence();

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureSigningSessionAsync(inputSigningSession, randomCancellationToken))
                    .ReturnsAsync(ensuredSigningSession);

            this.auditEventProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveAuditTrailAsync(inputSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(auditTrail);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.EnsureSigningSessionAsync(inputSigningSession, randomCancellationToken),
                    Times.Once);

            this.auditEventProcessingServiceMock.Verify(service =>
                service.RetrieveAuditTrailAsync(inputSigningSession.Id, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
