// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    [Collection(nameof(ClientTestCollection))]
    public partial class SigningSessionTests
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

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            // when
            ValueTask<SigningSession> signOutOfTurnTask =
                signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), signatureImage: null, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                signOutOfTurnTask.AsTask);

            SigningSession partlySignedSession =
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[0]), signatureImage: null, cancellationToken);

            SigningSession completedSession =
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), signatureImage: null, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), signatureImage: null, cancellationToken);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<Participant> signedParticipants =
                await signaryxClient.SigningSessions.RetrieveParticipantsAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            partlySignedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            completedSession.Status.Should().Be(SigningSessionStatus.Completed);
            repeatedSession.Status.Should().Be(SigningSessionStatus.Completed);

            signedParticipants.Select(participant => (participant.Id, participant.Status)).Should().BeEquivalentTo(
                [
                    (participants[0].Id, ParticipantStatus.Signed),
                    (participants[1].Id, ParticipantStatus.Signed)
                ]);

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

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            // when
            SigningSession declinedSession =
                await signaryxClient.SigningSessions.DeclineDocumentAsync(
                    CreateSigningAction(signingSession, participants[0]), cancellationToken);

            ValueTask<SigningSession> signAfterDeclineTask =
                signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[1]), signatureImage: null, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                signAfterDeclineTask.AsTask);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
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

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            // when
            await Task.WhenAll(
                SignWithRetryAsync(signaryxClient, signingSession, participants[0], cancellationToken),
                SignWithRetryAsync(signaryxClient, signingSession, participants[1], cancellationToken));

            SigningSession storedSession =
                await signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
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

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            await storageBroker.AuditEvents
                .Where(auditEvent => auditEvent.SigningSessionId == signingSession.Id
                    && auditEvent.Type == AuditEventType.SessionStarted)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(auditEvent => auditEvent.ActorId, "someone else"),
                    cancellationToken);

            // when
            ValueTask<List<AuditEvent>> retrieveAuditTrailTask =
                signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                retrieveAuditTrailTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseSessionIfDocumentIsNotTheStoredOneAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            signingSession.DocumentHash = $"{Guid.NewGuid():N}{Guid.NewGuid():N}";

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                signaryxClient.SigningSessions.CreateSigningSessionAsync(
                    signingSession, participants, signatureFields: [], cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                createSigningSessionTask.AsTask);

            ValueTask<SigningSession> retrieveSigningSessionTask =
                signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                retrieveSigningSessionTask.AsTask);
        }

        // A request that loses a race is refused with a validation error and can be repeated.
        private static async Task SignWithRetryAsync(
            ISignaryxClient signaryxClient,
            SigningSession signingSession,
            Participant participant,
            CancellationToken cancellationToken)
        {
            SigningAction signingAction = CreateSigningAction(signingSession, participant);

            try
            {
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    signingAction, signatureImage: null, cancellationToken);
            }
            catch (SigningSessionClientValidationException)
            {
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    signingAction, signatureImage: null, cancellationToken);
            }
        }

        private static async ValueTask StartSigningSessionAsync(
            ISignaryxClient signaryxClient,
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken)
        {
            await signaryxClient.SigningSessions.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

            await signaryxClient.SigningSessions.StartSigningSessionAsync(
                CreateSigningAction(signingSession), cancellationToken);
        }

        private static async ValueTask<SigningSession> CreateSigningSessionAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;
            Guid documentId = Guid.NewGuid();

            var document = new Document
            {
                Id = documentId,
                TenantId = Guid.NewGuid(),
                OriginalDocumentId = documentId,
                Version = 1,
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                CreatedDate = currentDate
            };

            Document storedDocument =
                await signaryxClient.Documents.AddDocumentAsync(
                    document, new MemoryStream(CreatePdf()), cancellationToken);

            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = storedDocument.TenantId,
                DocumentId = storedDocument.Id,
                DocumentHash = storedDocument.Hash,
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
