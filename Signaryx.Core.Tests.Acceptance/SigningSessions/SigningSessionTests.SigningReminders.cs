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
using Signaryx.Core.Models.Clients.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRemindSignersInTurnAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1, 1, 2]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            // when
            List<Participant> remindedTooEarly =
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            await SetStartedDateAsync(
                databaseName, signingSession, DateTimeOffset.UtcNow.AddDays(-1), cancellationToken);

            List<Participant> remindedFirst =
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<Participant> remindedAgain =
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            foreach (Participant participant in participants.Take(2))
            {
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participant), signatureImage: null, cancellationToken);
            }

            List<Participant> remindedAfterSigning =
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            await SetCompletedDateAsync(
                databaseName, signingSession, DateTimeOffset.UtcNow.AddDays(-1), cancellationToken);

            List<Participant> remindedLast =
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            remindedTooEarly.Should().BeEmpty();

            remindedFirst.Select(participant => participant.Id).Should()
                .BeEquivalentTo([participants[0].Id, participants[1].Id]);

            remindedAgain.Should().BeEmpty();
            remindedAfterSigning.Should().BeEmpty();

            remindedLast.Should().ContainSingle()
                .Which.Id.Should().Be(participants[2].Id);

            this.clientBroker.SigningReminderSender.GetSigningReminders(signingSession.Id)
                .Select(signingReminder => signingReminder.Email).Should()
                    .BeEquivalentTo(participants.Select(participant => participant.Email));
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRemindSignerOnceIfAskedTwiceAtTheSameTimeAsync(string databaseName)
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

            await SetStartedDateAsync(
                databaseName, signingSession, DateTimeOffset.UtcNow.AddDays(-1), cancellationToken);

            // when
            Task[] remindTasks =
                Enumerable.Range(start: 0, count: 4)
                    .Select(_ => RemindOrLoseRaceAsync(signaryxClient, signingSession, cancellationToken))
                        .ToArray();

            await Task.WhenAll(remindTasks);

            // then
            this.clientBroker.SigningReminderSender.GetSigningReminders(signingSession.Id)
                .Should().ContainSingle()
                    .Which.ParticipantId.Should().Be(participants[0].Id);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldNotRepeatReminderThatFailedToSendAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            ISignaryxClient clientWithoutSenders =
                this.clientBroker.CreateClientWithoutSenders(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            await SetStartedDateAsync(
                databaseName, signingSession, DateTimeOffset.UtcNow.AddDays(-1), cancellationToken);

            // when
            ValueTask<List<Participant>> remindTask =
                clientWithoutSenders.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            await Assert.ThrowsAsync<SigningReminderClientDependencyException>(
                remindTask.AsTask);

            List<Participant> remindedParticipants =
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            remindedParticipants.Should().BeEmpty();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToRemindSignersOfAnotherTenantAsync(string databaseName)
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
            ValueTask<List<Participant>> remindTask =
                signaryxClient.SigningReminders.RemindSignersAsync(
                    tenantId: Guid.NewGuid(), signingSession.Id, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningReminderClientValidationException>(
                remindTask.AsTask);
        }

        // Of several requests at the same moment, one records the reminder and the others can be refused.
        private static async Task RemindOrLoseRaceAsync(
            ISignaryxClient signaryxClient,
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            try
            {
                await signaryxClient.SigningReminders.RemindSignersAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);
            }
            catch (SigningReminderClientValidationException)
            { }
        }

        private async ValueTask SetStartedDateAsync(
            string databaseName,
            SigningSession signingSession,
            DateTimeOffset startedDate,
            CancellationToken cancellationToken)
        {
            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            await storageBroker.SigningSessions
                .Where(storedSession => storedSession.Id == signingSession.Id)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(storedSession => storedSession.UpdatedDate, startedDate),
                    cancellationToken);
        }

        private async ValueTask SetCompletedDateAsync(
            string databaseName,
            SigningSession signingSession,
            DateTimeOffset? completedDate,
            CancellationToken cancellationToken)
        {
            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            await storageBroker.Participants
                .Where(participant =>
                    participant.SigningSessionId == signingSession.Id
                        && participant.Status == ParticipantStatus.Signed)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(participant => participant.CompletedDate, completedDate),
                    cancellationToken);
        }
    }
}
