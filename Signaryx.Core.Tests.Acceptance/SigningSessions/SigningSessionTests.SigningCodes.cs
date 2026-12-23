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
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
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
        public async Task ShouldSignOnceCodeIsConfirmedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            // when
            ValueTask<SigningSession> signTooEarlyTask =
                signaryxClient.SigningSessions.SignDocumentAsync(
                    signingAction, signatureImage: null, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                signTooEarlyTask.AsTask);

            DateTimeOffset expirationDate =
                await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

            string code = GetSentCode(signingAction);

            ValueTask<Participant> confirmWrongCodeTask =
                signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                    signingAction, GetWrongCode(code), cancellationToken);

            await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                confirmWrongCodeTask.AsTask);

            Participant confirmedParticipant =
                await signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                    signingAction, code, cancellationToken);

            SigningSession completedSession =
                await signaryxClient.SigningSessions.SignDocumentAsync(
                    signingAction, signatureImage: null, cancellationToken);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            // then
            expirationDate.Should().BeCloseTo(DateTimeOffset.UtcNow.AddMinutes(10), TimeSpan.FromMinutes(1));
            confirmedParticipant.ConfirmedDate.Should().NotBeNull();
            completedSession.Status.Should().Be(SigningSessionStatus.Completed);

            auditTrail.Select(auditEvent => auditEvent.Type).Should().Equal(
                AuditEventType.SessionCreated,
                AuditEventType.SessionStarted,
                AuditEventType.ParticipantConfirmed,
                AuditEventType.ParticipantSigned,
                AuditEventType.SessionCompleted);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseCodeThatWasUsedAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);
            string code = GetSentCode(signingAction);

            await signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                signingAction, code, cancellationToken);

            // when
            ValueTask<Participant> confirmAgainTask =
                signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                    signingAction, code, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                confirmAgainTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldAcceptCodeOnceIfItIsEnteredTwiceAtTheSameTimeAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);
            string code = GetSentCode(signingAction);

            // when
            bool[] results = await Task.WhenAll(
                TryConfirmAsync(signaryxClient, signingAction, code, cancellationToken),
                TryConfirmAsync(signaryxClient, signingAction, code, cancellationToken));

            // then
            results.Count(isConfirmed => isConfirmed).Should().Be(1);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseRightCodeAfterFiveWrongOnesAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);
            string code = GetSentCode(signingAction);

            for (int attempt = 0; attempt < 5; attempt++)
            {
                bool isConfirmed = await TryConfirmAsync(
                    signaryxClient, signingAction, GetWrongCode(code), cancellationToken);

                isConfirmed.Should().BeFalse();
            }

            // when
            ValueTask<Participant> confirmTask =
                signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                    signingAction, code, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                confirmTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseExpiredCodeAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);
            string code = GetSentCode(signingAction);

            DateTimeOffset expiredDate = DateTimeOffset.UtcNow.AddSeconds(-1);

            await storageBroker.SigningCodes
                .Where(signingCode => signingCode.ParticipantId == signingAction.ParticipantId)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(signingCode => signingCode.ExpirationDate, expiredDate),
                    cancellationToken);

            // when
            ValueTask<Participant> confirmTask =
                signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                    signingAction, code, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                confirmTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldAcceptLatestCodeOnlyAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);
            string firstCode = GetSentCode(signingAction);

            ValueTask<DateTimeOffset> sendTooSoonTask =
                signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

            await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                sendTooSoonTask.AsTask);

            DateTimeOffset earlierDate = DateTimeOffset.UtcNow.AddMinutes(-2);

            await storageBroker.SigningCodes
                .Where(signingCode => signingCode.ParticipantId == signingAction.ParticipantId)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(signingCode => signingCode.CreatedDate, earlierDate),
                    cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);
            string latestCode = GetSentCode(signingAction);

            // when
            // Two random codes are the same once in a million times.
            bool isFirstCodeAccepted = firstCode != latestCode
                && await TryConfirmAsync(signaryxClient, signingAction, firstCode, cancellationToken);

            bool isLatestCodeAccepted =
                await TryConfirmAsync(signaryxClient, signingAction, latestCode, cancellationToken);

            // then
            isFirstCodeAccepted.Should().BeFalse();
            isLatestCodeAccepted.Should().BeTrue();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToSignIfConfirmationIsTooOldAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

            await signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                signingAction, GetSentCode(signingAction), cancellationToken);

            DateTimeOffset? oldConfirmedDate = DateTimeOffset.UtcNow.AddMinutes(-31);

            await storageBroker.Participants
                .Where(participant => participant.Id == signingAction.ParticipantId)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(participant => participant.ConfirmedDate, oldConfirmedDate),
                    cancellationToken);

            // when
            ValueTask<SigningSession> signTask =
                signaryxClient.SigningSessions.SignDocumentAsync(
                    signingAction, signatureImage: null, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                signTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldKeepCodeOutOfTheDatabaseAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            await using StorageBroker storageBroker =
                this.clientBroker.CreateStorageBroker(databaseName);

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

            // when
            SigningCode storedCode = await storageBroker.SigningCodes.SingleAsync(
                signingCode => signingCode.ParticipantId == signingAction.ParticipantId,
                cancellationToken);

            // then
            storedCode.Hash.Should().NotBe(GetSentCode(signingAction));
            storedCode.Hash.Length.Should().BeGreaterThan(64);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToSendCodeForAnotherTenantAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            signingAction.TenantId = Guid.NewGuid();

            // when
            ValueTask<DateTimeOffset> sendTask =
                signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                sendTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldReportMissingSenderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.CreateClientWithoutSenders(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            // when
            ValueTask<DateTimeOffset> sendTask =
                signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

            // then
            await Assert.ThrowsAsync<SigningCodeClientDependencyException>(
                sendTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSendOneCodeForRequestsAtTheSameMomentAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningAction signingAction =
                await StartSigningSessionWithCodeAsync(signaryxClient, cancellationToken);

            // when
            bool[] results =
                await Task.WhenAll(
                    Enumerable.Range(start: 0, count: 8)
                        .Select(_ => TrySendAsync(signaryxClient, signingAction, cancellationToken)));

            // then
            results.Count(isSent => isSent).Should().Be(1);
        }

        private static async Task<bool> TrySendAsync(
            ISignaryxClient signaryxClient,
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            try
            {
                await signaryxClient.SigningCodes.SendSigningCodeAsync(signingAction, cancellationToken);

                return true;
            }
            catch (SigningCodeClientValidationException)
            {
                return false;
            }
        }

        private static async ValueTask<SigningAction> StartSigningSessionWithCodeAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            participants[0].RequiresCode = true;

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            return CreateSigningAction(signingSession, participants[0]);
        }

        private static async Task<bool> TryConfirmAsync(
            ISignaryxClient signaryxClient,
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken)
        {
            try
            {
                await signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                    signingAction, code, cancellationToken);

                return true;
            }
            catch (SigningCodeClientValidationException)
            {
                return false;
            }
        }

        private string GetSentCode(SigningAction signingAction)
        {
            return this.clientBroker.SigningCodeSender
                .GetLatestMessage(signingAction.ParticipantId.Value)
                    .Code;
        }

        private static string GetWrongCode(string code) =>
            code == "000000" ? "000001" : "000000";
    }
}
