// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Tests.Acceptance.Brokers
{
    public partial class ApiBroker
    {
        private const string SigningsRelativeUrl = "api/v1/signings";

        private static readonly JsonSerializerOptions serializerOptions =
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                Converters = { new JsonStringEnumConverter() }
            };

        public async ValueTask<HttpResponseMessage> PostSigningAsync(
            byte[] file,
            string[] emails,
            int pageNumber,
            CancellationToken cancellationToken)
        {
            using var form = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(file);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(fileContent, name: "File", fileName: "Offer letter.pdf");

            for (int index = 0; index < emails.Length; index++)
            {
                form.Add(new StringContent($"Signer {index}"), name: $"Signers[{index}].Name");
                form.Add(new StringContent(emails[index]), name: $"Signers[{index}].Email");
                form.Add(new StringContent(pageNumber.ToString()), name: $"Signers[{index}].PageNumber");
            }

            return await Client.PostAsync(SigningsRelativeUrl, form, cancellationToken);
        }

        public async ValueTask<HttpResponseMessage> GetSigningAsync(
            Guid signingId,
            CancellationToken cancellationToken) =>
            await Client.GetAsync($"{SigningsRelativeUrl}/{signingId}", cancellationToken);

        public async ValueTask<HttpResponseMessage> PutSigningStatusAsync(
            Guid signingId,
            CancellationToken cancellationToken) =>
            await Client.PutAsync($"{SigningsRelativeUrl}/{signingId}/status", content: null, cancellationToken);

        public async ValueTask<HttpResponseMessage> GetSignedDocumentAsync(
            Guid signingId,
            CancellationToken cancellationToken) =>
            await Client.GetAsync($"{SigningsRelativeUrl}/{signingId}/document", cancellationToken);

        public async ValueTask<HttpResponseMessage> PostDocuSealWebhookAsync(
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                requestUri: $"api/v1/tenants/{TenantId}/docuseal-webhooks");

            request.Content = new StringContent(signingWebhook.Body, Encoding.UTF8, mediaType: "application/json");

            foreach ((string name, string value) in signingWebhook.Headers)
            {
                request.Headers.Add(name, value);
            }

            return await AnonymousClient.SendAsync(request, cancellationToken);
        }

        public static async ValueTask<Signing> ReadSigningAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Signing>(serializerOptions, cancellationToken);
        }
    }
}
