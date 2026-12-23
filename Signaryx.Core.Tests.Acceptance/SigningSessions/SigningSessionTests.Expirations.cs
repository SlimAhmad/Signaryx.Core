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
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldExpireSigningSessionPastItsDateAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            await SetExpirationDateAsync(
                databaseName, signingSession, DateTimeOffset.UtcNow.AddSeconds(-1), cancellationToken);

            SigningAction expireAction = CreateSigningAction(signingSession);

            // when
            List<SigningSession> openSessions =
                await signaryxClient.SigningSessions.RetrieveSigningSessionsByStatusAsync(
                    signingSession.TenantId, SigningSessionStatus.InProgress, cancellationToken);

            SigningSession expiredSession =
                await signaryxClient.SigningSessions.ExpireSigningSessionAsync(
                    expireAction, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.SigningSessions.ExpireSigningSessionAsync(
                    expireAction, cancellationToken);

            List<SigningSession> remainingSessions =
                await signaryxClient.SigningSessions.RetrieveSigningSessionsByStatusAsync(
                    signingSession.TenantId, SigningSessionStatus.InProgress, cancellationToken);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            openSessions.Should().ContainSingle()
                .Which.Id.Should().Be(signingSession.Id);

            expiredSession.Status.Should().Be(SigningSessionStatus.Expired);
            repeatedSession.Status.Should().Be(SigningSessionStatus.Expired);
            remainingSessions.Should().BeEmpty();

            auditTrail.Select(auditEvent => auditEvent.Type).Should().Equal(
                AuditEventType.SessionCreated,
                AuditEventType.SessionStarted,
                AuditEventType.SessionExpired);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToExpireSigningSessionBeforeItsDateAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            // when
            ValueTask<SigningSession> expireTask =
                signaryxClient.SigningSessions.ExpireSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                expireTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToExpireCancelledSigningSessionAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            await signaryxClient.SigningSessions.CancelSigningSessionAsync(
                CreateSigningAction(signingSession), cancellationToken);

            await SetExpirationDateAsync(
                databaseName, signingSession, DateTimeOffset.UtcNow.AddSeconds(-1), cancellationToken);

            // when
            ValueTask<SigningSession> expireTask =
                signaryxClient.SigningSessions.ExpireSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                expireTask.AsTask);
        }

        private async ValueTask SetExpirationDateAsync(
            string databaseName,
            SigningSession signingSession,
            DateTimeOffset? expirationDate,
            CancellationToken cancellationToken)
        {
            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            await storageBroker.SigningSessions
                .Where(storedSession => storedSession.Id == signingSession.Id)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(storedSession => storedSession.ExpirationDate, expirationDate),
                    cancellationToken);
        }
    }
}
