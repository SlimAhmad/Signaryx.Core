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
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldCollectSignaturesThroughProviderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            (SigningSession signingSession, List<Participant> participants) =
                await SendSigningSessionAsync(signaryxClient, cancellationToken);

            string reference = this.clientBroker.DocuSealServerBroker.FindReference(signingSession.Id);

            DocuSealServerBroker docuSealServerBroker = this.clientBroker.DocuSealServerBroker;

            // when
            SigningSession sentAgainSession =
                await signaryxClient.ProviderSignings.SendSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            ValueTask<SigningSession> signInsideSignaryxTask =
                signaryxClient.SigningSessions.SignDocumentAsync(
                    CreateSigningAction(signingSession, participants[0]), signatureImage: null, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                signInsideSignaryxTask.AsTask);

            docuSealServerBroker.SignAs(reference, participants[0].Id);

            SigningSession partlySignedSession =
                await signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                    signingSession.TenantId,
                    docuSealServerBroker.CreateFormWebhook(reference, participants[0].Id),
                    cancellationToken);

            docuSealServerBroker.SignAs(reference, participants[1].Id);
            SigningWebhook lastWebhook = docuSealServerBroker.CreateSubmissionWebhook(reference);

            SigningSession completedSession =
                await signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                    signingSession.TenantId, lastWebhook, cancellationToken);

            SigningSession repeatedSession =
                await signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                    signingSession.TenantId, lastWebhook, cancellationToken);

            Document signedDocument =
                await signaryxClient.ProviderSignings.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            Document repeatedDocument =
                await signaryxClient.ProviderSignings.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            docuSealServerBroker.CountSubmissions(signingSession.Id).Should().Be(1);
            sentAgainSession.Status.Should().Be(SigningSessionStatus.InProgress);
            partlySignedSession.Status.Should().Be(SigningSessionStatus.InProgress);
            completedSession.Status.Should().Be(SigningSessionStatus.Completed);
            repeatedSession.Status.Should().Be(SigningSessionStatus.Completed);
            signedDocument.Version.Should().Be(2);
            signedDocument.OriginalDocumentId.Should().Be(signingSession.DocumentId);
            repeatedDocument.Id.Should().Be(signedDocument.Id);

            // The test server returns the file it received, so an unchanged file has the same hash.
            signedDocument.Hash.Should().Be(signingSession.DocumentHash);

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
        public async Task ShouldRecordDeclineOnProviderRefreshAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            (SigningSession signingSession, List<Participant> participants) =
                await SendSigningSessionAsync(signaryxClient, cancellationToken);

            string reference = this.clientBroker.DocuSealServerBroker.FindReference(signingSession.Id);

            this.clientBroker.DocuSealServerBroker.DeclineAs(reference, participants[0].Id);

            // when
            SigningSession declinedSession =
                await signaryxClient.ProviderSignings.RefreshSigningSessionAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            declinedSession.Status.Should().Be(SigningSessionStatus.Declined);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldCancelSigningSessionAtProviderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            (SigningSession signingSession, List<Participant> participants) =
                await SendSigningSessionAsync(signaryxClient, cancellationToken);

            string reference = this.clientBroker.DocuSealServerBroker.FindReference(signingSession.Id);

            // when
            SigningSession cancelledSession =
                await signaryxClient.ProviderSignings.CancelSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            // then
            cancelledSession.Status.Should().Be(SigningSessionStatus.Cancelled);

            this.clientBroker.DocuSealServerBroker.RetrieveArchiveDate(reference)
                .Should().NotBeNull();
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseForgedProviderWebhookAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            (SigningSession signingSession, List<Participant> participants) =
                await SendSigningSessionAsync(signaryxClient, cancellationToken);

            string reference = this.clientBroker.DocuSealServerBroker.FindReference(signingSession.Id);

            this.clientBroker.DocuSealServerBroker.SignAs(reference, participants[0].Id);

            SigningWebhook forgedWebhook =
                this.clientBroker.DocuSealServerBroker.CreateFormWebhook(reference, participants[0].Id);

            forgedWebhook.Body = forgedWebhook.Body.Replace("form.completed", "form.declined");

            // when
            ValueTask<SigningSession> forgedWebhookTask =
                signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                    signingSession.TenantId, forgedWebhook, cancellationToken);

            // then
            await Assert.ThrowsAsync<ProviderSigningClientValidationException>(
                forgedWebhookTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseProviderWebhookForAnotherTenantAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            (SigningSession signingSession, List<Participant> participants) =
                await SendSigningSessionAsync(signaryxClient, cancellationToken);

            string reference = this.clientBroker.DocuSealServerBroker.FindReference(signingSession.Id);

            SigningWebhook signingWebhook =
                this.clientBroker.DocuSealServerBroker.CreateFormWebhook(reference, participants[0].Id);

            // when
            ValueTask<SigningSession> otherTenantTask =
                signaryxClient.ProviderSignings.ProcessSigningWebhookAsync(
                    tenantId: Guid.NewGuid(), signingWebhook, cancellationToken);

            // then
            await Assert.ThrowsAsync<ProviderSigningClientValidationException>(
                otherTenantTask.AsTask);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseToSendIfThereIsNoProviderAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            ISignaryxClient clientWithoutProvider =
                this.clientBroker.CreateClientWithoutSenders(databaseName);

            (SigningSession signingSession, _) =
                await CreateProviderSessionAsync(signaryxClient, cancellationToken);

            // when
            ValueTask<SigningSession> sendTask =
                clientWithoutProvider.ProviderSignings.SendSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            await Assert.ThrowsAsync<ProviderSigningClientDependencyException>(
                sendTask.AsTask);

            SigningSession sentLaterSession =
                await signaryxClient.ProviderSignings.SendSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            // then
            sentLaterSession.Status.Should().Be(SigningSessionStatus.InProgress);

            this.clientBroker.DocuSealServerBroker.CountSubmissions(signingSession.Id)
                .Should().Be(1);
        }

        // DocuSeal accepts a field on a missing page, and then completes without a visible signature.
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseProviderSessionIfSignatureFieldIsOnMissingPageAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            signingSession.ProviderName = "DocuSeal";
            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1, 2]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            signatureFields[1].PageNumber = 2;

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                signaryxClient.SigningSessions.CreateSigningSessionAsync(
                    signingSession, participants, signatureFields, cancellationToken);

            await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                createSigningSessionTask.AsTask);

            ValueTask<SigningSession> sendSigningSessionTask =
                signaryxClient.ProviderSignings.SendSigningSessionAsync(
                    CreateSigningAction(signingSession), cancellationToken);

            await Assert.ThrowsAsync<ProviderSigningClientValidationException>(
                sendSigningSessionTask.AsTask);

            // then
            this.clientBroker.DocuSealServerBroker.CountSubmissions(signingSession.Id)
                .Should().Be(0);
        }

        private static async ValueTask<(SigningSession, List<Participant>)> SendSigningSessionAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            (SigningSession signingSession, List<Participant> participants) =
                await CreateProviderSessionAsync(signaryxClient, cancellationToken);

            await signaryxClient.ProviderSignings.SendSigningSessionAsync(
                CreateSigningAction(signingSession), cancellationToken);

            return (signingSession, participants);
        }

        private static async ValueTask<(SigningSession, List<Participant>)> CreateProviderSessionAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            signingSession.ProviderName = "DocuSeal";
            List<Participant> participants = CreateParticipants(signingSession, signingOrders: [1, 2]);

            List<SignatureField> signatureFields =
                CreateSignatureFields(signingSession, participants);

            await signaryxClient.SigningSessions.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

            return (signingSession, participants);
        }
    }
}
