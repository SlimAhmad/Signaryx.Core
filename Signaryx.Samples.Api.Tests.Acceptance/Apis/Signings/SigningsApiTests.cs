// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Tests.Acceptance.Brokers;

namespace Signaryx.Samples.Api.Tests.Acceptance.Apis.Signings
{
    [Collection(nameof(ApiTestCollection))]
    public class SigningsApiTests
    {
        private static readonly string[] emails = ["first@example.com", "second@example.com"];
        private readonly ApiBroker apiBroker;

        public SigningsApiTests(ApiBroker apiBroker) =>
            this.apiBroker = apiBroker;

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        [Fact]
        public async Task ShouldCompleteSigningThroughWebhooksAsync()
        {
            // given
            Signing postedSigning = await PostSigningAsync();
            string reference = this.apiBroker.DocuSealServerBroker.FindReference(postedSigning.Id);
            Guid[] participantIds = FindParticipantIds();

            // when
            await SignAsync(reference, participantIds[0]);
            Signing partlySignedSigning = await GetSigningAsync(postedSigning.Id);
            await SignAsync(reference, participantIds[1]);
            Signing completedSigning = await GetSigningAsync(postedSigning.Id);

            using HttpResponseMessage documentResponse =
                await this.apiBroker.GetSignedDocumentAsync(postedSigning.Id, TestToken);

            // then
            postedSigning.Status.Should().Be(SigningSessionStatus.InProgress);
            partlySignedSigning.Status.Should().Be(SigningSessionStatus.InProgress);
            completedSigning.Status.Should().Be(SigningSessionStatus.Completed);
            documentResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            documentResponse.Content.Headers.ContentType.MediaType.Should().Be("application/pdf");

            // The stand-in returns the file it received.
            (await documentResponse.Content.ReadAsByteArrayAsync(TestToken)).Should().Equal(CreatePdf());
        }

        [Fact]
        public async Task ShouldRefreshSigningStatusAsync()
        {
            // given
            Signing postedSigning = await PostSigningAsync();
            string reference = this.apiBroker.DocuSealServerBroker.FindReference(postedSigning.Id);
            this.apiBroker.DocuSealServerBroker.DeclineAs(reference, FindParticipantIds()[0]);

            // when
            using HttpResponseMessage response =
                await this.apiBroker.PutSigningStatusAsync(postedSigning.Id, TestToken);

            // then
            Signing refreshedSigning = await ApiBroker.ReadSigningAsync(response, TestToken);
            refreshedSigning.Status.Should().Be(SigningSessionStatus.Declined);
        }

        [Fact]
        public async Task ShouldRefuseForgedWebhookAsync()
        {
            // given
            Signing postedSigning = await PostSigningAsync();
            string reference = this.apiBroker.DocuSealServerBroker.FindReference(postedSigning.Id);
            Guid participantId = FindParticipantIds()[0];
            this.apiBroker.DocuSealServerBroker.SignAs(reference, participantId);

            SigningWebhook forgedWebhook =
                this.apiBroker.DocuSealServerBroker.CreateFormWebhook(reference, participantId);

            forgedWebhook.Body = forgedWebhook.Body.Replace("form.completed", "form.declined");

            // when
            using HttpResponseMessage response =
                await this.apiBroker.PostDocuSealWebhookAsync(forgedWebhook, TestToken);

            // then
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ShouldReturnBadRequestIfDocumentIsNotSignedYetAsync()
        {
            // given
            Signing postedSigning = await PostSigningAsync();

            // when
            using HttpResponseMessage response =
                await this.apiBroker.GetSignedDocumentAsync(postedSigning.Id, TestToken);

            // then
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ShouldReturnBadRequestIfPageIsMissingAsync()
        {
            // given . when
            using HttpResponseMessage response =
                await this.apiBroker.PostSigningAsync(CreatePdf(), emails, pageNumber: 2, TestToken);

            // then
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ShouldReturnBadRequestIfFormIsEmptyAsync()
        {
            // given
            using var form = new MultipartFormDataContent { { new StringContent("value"), "other" } };

            // when
            using HttpResponseMessage response =
                await this.apiBroker.Client.PostAsync("api/v1/signings", form, TestToken);

            // then
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            string error = await response.Content.ReadAsStringAsync(TestToken);
            error.Should().Contain("File is required").And.Contain("At least one signer is required");
        }

        [Fact]
        public async Task ShouldReturnNotFoundIfSigningDoesNotExistAsync()
        {
            // given . when
            using HttpResponseMessage response =
                await this.apiBroker.GetSigningAsync(signingId: Guid.NewGuid(), TestToken);

            // then
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task ShouldReturnUnauthorizedWithoutApiKeyAsync()
        {
            // given . when
            using HttpResponseMessage response =
                await this.apiBroker.AnonymousClient.GetAsync($"api/v1/signings/{Guid.NewGuid()}", TestToken);

            // then
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        private async ValueTask<Signing> PostSigningAsync()
        {
            using HttpResponseMessage response =
                await this.apiBroker.PostSigningAsync(CreatePdf(), emails, pageNumber: 1, TestToken);

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            return await ApiBroker.ReadSigningAsync(response, TestToken);
        }

        private async ValueTask<Signing> GetSigningAsync(Guid signingId)
        {
            using HttpResponseMessage response =
                await this.apiBroker.GetSigningAsync(signingId, TestToken);

            return await ApiBroker.ReadSigningAsync(response, TestToken);
        }

        private async ValueTask SignAsync(string reference, Guid participantId)
        {
            this.apiBroker.DocuSealServerBroker.SignAs(reference, participantId);

            using HttpResponseMessage response =
                await this.apiBroker.PostDocuSealWebhookAsync(
                    this.apiBroker.DocuSealServerBroker.CreateFormWebhook(reference, participantId), TestToken);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        // The API doesn't return them, so they come from what DocuSeal received: signaryx:<session>:<participant>.
        private Guid[] FindParticipantIds()
        {
            return this.apiBroker.DocuSealServerBroker.LastSubmissionRequest["submitters"].AsArray()
                .Select(submitter => Guid.Parse(((string)submitter["external_id"]).Split(':')[2]))
                    .ToArray();
        }

        private static byte[] CreatePdf()
        {
            string[] objects =
            [
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] >>"
            ];

            var pdf = new StringBuilder("%PDF-1.7\n");
            var offsets = new StringBuilder();

            foreach ((int index, string body) in objects.Index())
            {
                offsets.Append($"{pdf.Length:D10} 00000 n \n");
                pdf.Append($"{index + 1} 0 obj\n{body}\nendobj\n");
            }

            int tableOffset = pdf.Length;

            pdf.Append($"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n{offsets}");
            pdf.Append($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\n");
            pdf.Append($"startxref\n{tableOffset}\n%%EOF");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }
    }
}
