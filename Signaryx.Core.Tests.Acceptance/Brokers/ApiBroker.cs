// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Services.Foundations.SignerTokens;
using Signaryx.Core.Clients;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    // An application as a user of the library would write it, on a free port of this machine.
    public sealed class ApiBroker : IAsyncDisposable
    {
        private const string SigningUrl = "api/signaryx/v1/signings/current";
        private readonly WebApplication webApplication;
        private readonly HttpClient httpClient;

        private ApiBroker(WebApplication webApplication)
        {
            this.webApplication = webApplication;
            this.httpClient = new HttpClient();
            this.httpClient.BaseAddress = new Uri(webApplication.Urls.Single());
        }

        public Uri Address => this.httpClient.BaseAddress;

        public static async ValueTask<ApiBroker> StartAsync(
            ISignaryxClient signaryxClient,
            CancellationToken cancellationToken)
        {
            WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Logging.ClearProviders();
            builder.Services.AddSingleton(signaryxClient);
            builder.Services.AddSignaryxEndpoints();
            WebApplication webApplication = builder.Build();
            webApplication.UseAuthentication();
            webApplication.UseAuthorization();
            webApplication.MapControllers();
            await webApplication.StartAsync(cancellationToken);

            return new ApiBroker(webApplication);
        }

        public async ValueTask<string> CreateSignerTokenAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            DateTimeOffset expirationDate,
            CancellationToken cancellationToken)
        {
            await using AsyncServiceScope serviceScope = this.webApplication.Services.CreateAsyncScope();

            ISignerTokenService signerTokenService =
                serviceScope.ServiceProvider.GetRequiredService<ISignerTokenService>();

            var signer = new Signer
            {
                TenantId = tenantId,
                SigningSessionId = signingSessionId,
                ParticipantId = participantId
            };

            return await signerTokenService.AddSignerTokenAsync(signer, expirationDate, cancellationToken);
        }

        public async ValueTask<HttpResponseMessage> GetSigningAsync(
            string signerToken,
            string relativeUrl,
            CancellationToken cancellationToken)
        {
            return await SendAsync(HttpMethod.Get, signerToken, relativeUrl, content: null, cancellationToken);
        }

        public async ValueTask<HttpResponseMessage> PostSigningAsync(
            string signerToken,
            string relativeUrl,
            object form,
            CancellationToken cancellationToken)
        {
            using JsonContent content = form is null ? null : JsonContent.Create(form);

            return await SendAsync(HttpMethod.Post, signerToken, relativeUrl, content, cancellationToken);
        }

        public async ValueTask<HttpResponseMessage> PostSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"api/signaryx/v1/tenants/{tenantId}/signing-webhooks");

            request.Content = new StringContent(signingWebhook.Body, Encoding.UTF8, "application/json");

            foreach (KeyValuePair<string, string> header in signingWebhook.Headers)
            {
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return await this.httpClient.SendAsync(request, cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            this.httpClient.Dispose();
            await this.webApplication.DisposeAsync();
        }

        private async ValueTask<HttpResponseMessage> SendAsync(
            HttpMethod method,
            string signerToken,
            string relativeUrl,
            HttpContent content,
            CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(method, SigningUrl + relativeUrl);
            request.Content = content;

            if (signerToken is not null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", signerToken);
            }

            return await this.httpClient.SendAsync(request, cancellationToken);
        }
    }
}
