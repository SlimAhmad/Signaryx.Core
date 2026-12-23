// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Models.Controllers.Signings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldSignThroughEndpointsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using ApiBroker apiBroker =
                await ApiBroker.StartAsync(signaryxClient, cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            participants[0].RequiresCode = true;

            await StartSigningSessionAsync(
                signaryxClient,
                signingSession,
                participants,
                CreateSignatureFields(signingSession, participants),
                cancellationToken);

            string firstToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[0], cancellationToken);

            string secondToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[1], cancellationToken);

            var signatureForm = new SignatureForm { Image = CreateImage(SKColors.Blue) };

            // when
            Signing firstSigning =
                await ReadSigningAsync(
                    await apiBroker.GetSigningAsync(firstToken, "", cancellationToken),
                    HttpStatusCode.OK,
                    cancellationToken);

            Signing waitingSigning =
                await ReadSigningAsync(
                    await apiBroker.GetSigningAsync(secondToken, "", cancellationToken),
                    HttpStatusCode.OK,
                    cancellationToken);

            byte[] originalContent =
                await ReadDocumentAsync(apiBroker, firstToken, cancellationToken);

            using HttpResponseMessage unconfirmedResponse =
                await apiBroker.PostSigningAsync(firstToken, "/signatures", signatureForm, cancellationToken);

            using HttpResponseMessage codeResponse =
                await apiBroker.PostSigningAsync(firstToken, "/codes", form: null, cancellationToken);

            string code = GetSentCode(CreateSigningAction(signingSession, participants[0]));

            using HttpResponseMessage wrongCodeResponse =
                await apiBroker.PostSigningAsync(
                    firstToken, "/confirmations", new SigningCodeForm { Code = GetWrongCode(code) }, cancellationToken);

            Signing confirmedSigning =
                await ReadSigningAsync(
                    await apiBroker.PostSigningAsync(
                        firstToken, "/confirmations", new SigningCodeForm { Code = code }, cancellationToken),
                    HttpStatusCode.Created,
                    cancellationToken);

            using HttpResponseMessage outOfTurnResponse =
                await apiBroker.PostSigningAsync(secondToken, "/signatures", signatureForm, cancellationToken);

            Signing signedSigning =
                await ReadSigningAsync(
                    await apiBroker.PostSigningAsync(firstToken, "/signatures", signatureForm, cancellationToken),
                    HttpStatusCode.Created,
                    cancellationToken);

            Signing completedSigning =
                await ReadSigningAsync(
                    await apiBroker.PostSigningAsync(secondToken, "/signatures", signatureForm, cancellationToken),
                    HttpStatusCode.Created,
                    cancellationToken);

            byte[] signedContent =
                await ReadDocumentAsync(apiBroker, firstToken, cancellationToken);

            // then
            firstSigning.SignerName.Should().Be(participants[0].Name);
            firstSigning.DocumentName.Should().Be("Offer letter.pdf");
            firstSigning.IsTurn.Should().BeTrue();
            firstSigning.RequiresCode.Should().BeTrue();
            firstSigning.ConfirmedDate.Should().BeNull();
            firstSigning.Fields.Should().ContainSingle().Which.PageNumber.Should().BePositive();
            waitingSigning.IsTurn.Should().BeFalse();
            unconfirmedResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            codeResponse.StatusCode.Should().Be(HttpStatusCode.Created);
            wrongCodeResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            confirmedSigning.ConfirmedDate.Should().NotBeNull();
            outOfTurnResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            signedSigning.SignerStatus.Should().Be(ParticipantStatus.Signed);
            signedSigning.Status.Should().Be(SigningSessionStatus.InProgress);
            completedSigning.Status.Should().Be(SigningSessionStatus.Completed);
            Encoding.ASCII.GetString(originalContent, index: 0, count: 5).Should().Be("%PDF-");
            Encoding.ASCII.GetString(signedContent, index: 0, count: 5).Should().Be("%PDF-");
            signedContent.Should().NotEqual(originalContent);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldDeclineThroughEndpointsAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using ApiBroker apiBroker =
                await ApiBroker.StartAsync(signaryxClient, cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            string signerToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[0], cancellationToken);

            // when
            Signing declinedSigning =
                await ReadSigningAsync(
                    await apiBroker.PostSigningAsync(
                        signerToken, "/declines", new DeclineForm { Reason = "Wrong salary" }, cancellationToken),
                    HttpStatusCode.Created,
                    cancellationToken);

            using HttpResponseMessage documentResponse =
                await apiBroker.GetSigningAsync(signerToken, "/document", cancellationToken);

            List<AuditEvent> auditTrail =
                await signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            declinedSigning.Status.Should().Be(SigningSessionStatus.Declined);
            declinedSigning.SignerStatus.Should().Be(ParticipantStatus.Declined);
            documentResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            auditTrail.Last().Detail.Should().Be("Wrong salary");
            auditTrail.Last().IpAddress.Should().Be("127.0.0.1");
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldRefuseEndpointsWithoutValidSignerTokenAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using ApiBroker apiBroker =
                await ApiBroker.StartAsync(signaryxClient, cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            string validToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[0], cancellationToken);

            string expiredToken =
                await apiBroker.CreateSignerTokenAsync(
                    signingSession.TenantId,
                    signingSession.Id,
                    participants[0].Id,
                    DateTimeOffset.UtcNow.AddMinutes(-1),
                    cancellationToken);

            string otherTenantToken =
                await apiBroker.CreateSignerTokenAsync(
                    tenantId: Guid.NewGuid(),
                    signingSession.Id,
                    participants[0].Id,
                    DateTimeOffset.UtcNow.AddDays(1),
                    cancellationToken);

            string strangerToken =
                await apiBroker.CreateSignerTokenAsync(
                    signingSession.TenantId,
                    signingSession.Id,
                    participantId: Guid.NewGuid(),
                    DateTimeOffset.UtcNow.AddDays(1),
                    cancellationToken);

            string changedToken = validToken[..^4] + (validToken.EndsWith("AAAA") ? "BBBB" : "AAAA");

            // when . then
            foreach (string refusedToken in new[] { null, "some-token", expiredToken, changedToken })
            {
                await AssertRefusedAsync(apiBroker, refusedToken, HttpStatusCode.Unauthorized, cancellationToken);
            }

            await AssertRefusedAsync(apiBroker, otherTenantToken, HttpStatusCode.BadRequest, cancellationToken);
            await AssertRefusedAsync(apiBroker, strangerToken, HttpStatusCode.NotFound, cancellationToken);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer)]
        [InlineData(ClientBroker.PostgreSql)]
        public async Task ShouldReceiveProviderWebhookThroughEndpointAsync(string databaseName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using ApiBroker apiBroker =
                await ApiBroker.StartAsync(signaryxClient, cancellationToken);

            (SigningSession signingSession, List<Participant> participants) =
                await SendSigningSessionAsync(signaryxClient, cancellationToken);

            DocuSealServerBroker docuSealServerBroker = this.clientBroker.DocuSealServerBroker;
            string reference = docuSealServerBroker.FindReference(signingSession.Id);
            participants.ForEach(participant => docuSealServerBroker.SignAs(reference, participant.Id));
            docuSealServerBroker.SetSlug(reference, participants[0].Id, slug: "first-signer");
            SigningWebhook signingWebhook = docuSealServerBroker.CreateSubmissionWebhook(reference);

            var forgedWebhook = new SigningWebhook
            {
                Body = signingWebhook.Body + " ",
                Headers = signingWebhook.Headers
            };

            string signerToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[0], cancellationToken);

            // when
            using HttpResponseMessage pageResponse =
                await apiBroker.GetSigningAsync(signerToken, "/page", cancellationToken);

            SigningPage signingPage =
                await pageResponse.Content.ReadFromJsonAsync<SigningPage>(cancellationToken);

            using HttpResponseMessage forgedResponse =
                await apiBroker.PostSigningWebhookAsync(signingSession.TenantId, forgedWebhook, cancellationToken);

            Signing openSigning =
                await ReadSigningAsync(
                    await apiBroker.GetSigningAsync(signerToken, "", cancellationToken),
                    HttpStatusCode.OK,
                    cancellationToken);

            using HttpResponseMessage webhookResponse =
                await apiBroker.PostSigningWebhookAsync(signingSession.TenantId, signingWebhook, cancellationToken);

            Signing completedSigning =
                await ReadSigningAsync(
                    await apiBroker.GetSigningAsync(signerToken, "", cancellationToken),
                    HttpStatusCode.OK,
                    cancellationToken);

            using HttpResponseMessage closedPageResponse =
                await apiBroker.GetSigningAsync(signerToken, "/page", cancellationToken);

            byte[] signedContent =
                await ReadDocumentAsync(apiBroker, signerToken, cancellationToken);

            // then
            pageResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            signingPage.Address.AbsolutePath.Should().Be("/s/first-signer");
            closedPageResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            forgedResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            openSigning.Status.Should().Be(SigningSessionStatus.InProgress);
            openSigning.IsTurn.Should().BeFalse();
            openSigning.ProviderName.Should().Be("DocuSeal");
            webhookResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            (await webhookResponse.Content.ReadAsStringAsync(cancellationToken)).Should().BeEmpty();
            completedSigning.Status.Should().Be(SigningSessionStatus.Completed);
            signedContent.Should().NotBeEmpty();
        }

        private static async ValueTask AssertRefusedAsync(
            ApiBroker apiBroker,
            string signerToken,
            HttpStatusCode expectedStatusCode,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage signingResponse =
                await apiBroker.GetSigningAsync(signerToken, "", cancellationToken);

            using HttpResponseMessage documentResponse =
                await apiBroker.GetSigningAsync(signerToken, "/document", cancellationToken);

            using HttpResponseMessage signatureResponse =
                await apiBroker.PostSigningAsync(signerToken, "/signatures", new SignatureForm(), cancellationToken);

            signingResponse.StatusCode.Should().Be(expectedStatusCode);
            documentResponse.StatusCode.Should().Be(expectedStatusCode);
            signatureResponse.StatusCode.Should().Be(expectedStatusCode);
        }

        private static async ValueTask<string> CreateSignerTokenAsync(
            ApiBroker apiBroker,
            SigningSession signingSession,
            Participant participant,
            CancellationToken cancellationToken)
        {
            return await apiBroker.CreateSignerTokenAsync(
                signingSession.TenantId,
                signingSession.Id,
                participant.Id,
                DateTimeOffset.UtcNow.AddDays(1),
                cancellationToken);
        }

        private static async ValueTask<Signing> ReadSigningAsync(
            HttpResponseMessage response,
            HttpStatusCode expectedStatusCode,
            CancellationToken cancellationToken)
        {
            using (response)
            {
                response.StatusCode.Should().Be(
                    expectedStatusCode, await response.Content.ReadAsStringAsync(cancellationToken));

                response.Headers.CacheControl.NoStore.Should().BeTrue();

                return await response.Content.ReadFromJsonAsync<Signing>(cancellationToken);
            }
        }

        private static async ValueTask<byte[]> ReadDocumentAsync(
            ApiBroker apiBroker,
            string signerToken,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage response =
                await apiBroker.GetSigningAsync(signerToken, "/document", cancellationToken);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Headers.ContentDisposition.DispositionType.Should().Be("attachment");

            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
    }
}
