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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Foundations.AuditEvents;
using Signaryx.Core.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Processings.AuditEvents;
using Signaryx.Core.Services.Processings.Participants;
using Signaryx.Core.Services.Processings.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    [Collection(nameof(ClientTestCollection))]
    public class SigningSessionTests
    {
        private readonly ClientBroker clientBroker;

        public SigningSessionTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldCompleteSessionOnceEveryoneSignedInOrderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISigningSessionOrchestrationService signingSessionOrchestrationService =
                CreateSigningSessionOrchestrationService(storageBroker);

            SigningSession signingSession = CreateSigningSession();

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            await StartSigningSessionAsync(
                signingSessionOrchestrationService, signingSession, participants, cancellationToken);

            // when
            ValueTask<SigningSession> signOutOfTurnTask =
                signingSessionOrchestrationService.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), cancellationToken);

            await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyValidationException>(
                signOutOfTurnTask.AsTask);

            SigningSession partlySignedSession =
                await signingSessionOrchestrationService.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[0]), cancellationToken);

            SigningSession completedSession =
                await signingSessionOrchestrationService.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), cancellationToken);

            SigningSession repeatedSession =
                await signingSessionOrchestrationService.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), cancellationToken);

            List<AuditEvent> auditTrail =
                await signingSessionOrchestrationService.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            partlySignedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            completedSession.Status.Should().Be(SigningSessionStatus.Completed);
            repeatedSession.Status.Should().Be(SigningSessionStatus.Completed);

            auditTrail.Select(auditEvent => (auditEvent.Type, auditEvent.ParticipantId)).Should().Equal(
                (AuditEventType.SessionCreated, null),
                (AuditEventType.SessionStarted, null),
                (AuditEventType.ParticipantSigned, participants[0].Id),
                (AuditEventType.ParticipantSigned, participants[1].Id),
                (AuditEventType.SessionCompleted, null));
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldCloseSessionOnDeclineAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISigningSessionOrchestrationService signingSessionOrchestrationService =
                CreateSigningSessionOrchestrationService(storageBroker);

            SigningSession signingSession = CreateSigningSession();

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            await StartSigningSessionAsync(
                signingSessionOrchestrationService, signingSession, participants, cancellationToken);

            // when
            SigningSession declinedSession =
                await signingSessionOrchestrationService.DeclineDocumentAsync(
                    CreateSigningAction(signingSession, participants[0]), cancellationToken);

            ValueTask<SigningSession> signAfterDeclineTask =
                signingSessionOrchestrationService.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), cancellationToken);

            await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                signAfterDeclineTask.AsTask);

            List<AuditEvent> auditTrail =
                await signingSessionOrchestrationService.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            declinedSession.Status.Should().Be(SigningSessionStatus.Declined);
            auditTrail.Last().Type.Should().Be(AuditEventType.ParticipantDeclined);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldCompleteSessionIfLastParticipantsSignAtTheSameTimeAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker firstStorageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            await using StorageBroker secondStorageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISigningSessionOrchestrationService firstService =
                CreateSigningSessionOrchestrationService(firstStorageBroker);

            ISigningSessionOrchestrationService secondService =
                CreateSigningSessionOrchestrationService(secondStorageBroker);

            SigningSession signingSession = CreateSigningSession();

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 1]);

            await StartSigningSessionAsync(
                firstService, signingSession, participants, cancellationToken);

            // when
            await Task.WhenAll(
                SignWithRetryAsync(firstService, signingSession, participants[0], cancellationToken),
                SignWithRetryAsync(secondService, signingSession, participants[1], cancellationToken));

            SigningSession storedSession =
                await firstStorageBroker.SelectSigningSessionByIdAsync(
                    signingSession.Id, cancellationToken);

            List<AuditEvent> auditTrail =
                await firstService.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            storedSession.Status.Should().Be(SigningSessionStatus.Completed);

            auditTrail.Count(auditEvent => auditEvent.Type == AuditEventType.ParticipantSigned)
                .Should().Be(2);

            auditTrail.Count(auditEvent => auditEvent.Type == AuditEventType.SessionCompleted)
                .Should().Be(1);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseAuditTrailIfItWasChangedInTheDatabaseAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISigningSessionOrchestrationService signingSessionOrchestrationService =
                CreateSigningSessionOrchestrationService(storageBroker);

            SigningSession signingSession = CreateSigningSession();

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signingSessionOrchestrationService, signingSession, participants, cancellationToken);

            await storageBroker.AuditEvents
                .Where(auditEvent => auditEvent.SigningSessionId == signingSession.Id
                    && auditEvent.Type == AuditEventType.SessionStarted)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(auditEvent => auditEvent.ActorId, "someone else"),
                    cancellationToken);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                signingSessionOrchestrationService.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyValidationException>(
                retrieveAuditTrailTask.AsTask);
        }

        // A request that loses a race is refused with a dependency validation error and can be repeated.
        private static async Task SignWithRetryAsync(
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            SigningSession signingSession,
            Participant participant,
            CancellationToken cancellationToken)
        {
            SigningAction signingAction = CreateSigningAction(signingSession, participant);

            try
            {
                await signingSessionOrchestrationService.SignDocumentAsync(
                    signingAction, cancellationToken);
            }
            catch (SigningSessionOrchestrationDependencyValidationException)
            {
                await signingSessionOrchestrationService.SignDocumentAsync(
                    signingAction, cancellationToken);
            }
        }

        private static async ValueTask StartSigningSessionAsync(
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            SigningSession signingSession,
            List<Participant> participants,
            CancellationToken cancellationToken)
        {
            await signingSessionOrchestrationService.CreateSigningSessionAsync(
                signingSession, participants, cancellationToken);

            await signingSessionOrchestrationService.StartSigningSessionAsync(
                CreateSigningAction(signingSession), cancellationToken);
        }

        private static ISigningSessionOrchestrationService CreateSigningSessionOrchestrationService(
            StorageBroker storageBroker)
        {
            var dateTimeBroker = new DateTimeBroker();
            var loggingBroker = new LoggingBroker(NullLogger<LoggingBroker>.Instance);

            return new SigningSessionOrchestrationService(
                signingSessionProcessingService: new SigningSessionProcessingService(
                    new SigningSessionService(storageBroker, dateTimeBroker, loggingBroker),
                    dateTimeBroker,
                    loggingBroker),

                participantProcessingService: new ParticipantProcessingService(
                    new ParticipantService(storageBroker, dateTimeBroker, loggingBroker),
                    dateTimeBroker,
                    loggingBroker),

                auditEventProcessingService: new AuditEventProcessingService(
                    new AuditEventService(storageBroker, dateTimeBroker, loggingBroker),
                    dateTimeBroker,
                    loggingBroker),

                dateTimeBroker: dateTimeBroker,
                loggingBroker: loggingBroker);
        }

        private static SigningSession CreateSigningSession()
        {
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;

            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid(),
                DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}",
                Status = SigningSessionStatus.Created,
                ExpirationDate = currentDate.AddDays(7),
                CreatedBy = Guid.NewGuid().ToString(),
                CreatedDate = currentDate,
                UpdatedDate = currentDate
            };
        }

        private static List<Participant> CreateParticipants(
            SigningSession signingSession,
            int[] signingOrders)
        {
            return signingOrders.Select((signingOrder, index) =>
                new Participant
                {
                    Id = Guid.NewGuid(),
                    TenantId = signingSession.TenantId,
                    SigningSessionId = signingSession.Id,
                    Name = $"Signer {index + 1}",
                    Email = $"signer{index + 1}@example.com",
                    Role = "Signer",
                    SigningOrder = signingOrder,
                    Status = ParticipantStatus.Pending,
                    CompletedDate = null,
                    CreatedDate = signingSession.CreatedDate
                }).ToList();
        }

        private static SigningAction CreateSigningAction(
            SigningSession signingSession,
            Participant participant = null)
        {
            return new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participant?.Id,
                ActorId = participant?.Email ?? signingSession.CreatedBy,
                Detail = "Acceptance test",
                IpAddress = "203.0.113.7",
                UserAgent = "Signaryx acceptance tests"
            };
        }
    }
}
