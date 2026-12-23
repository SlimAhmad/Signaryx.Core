// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Brokers.Apis
{
    internal class SigningApiBroker : ISigningApiBroker
    {
        private const string RelativeUrl = "api/signaryx/v1/signings/current";
        private readonly HttpClient httpClient;
        private readonly string signingUrl;
        private readonly string signerToken;

        public SigningApiBroker(SigningConfiguration signingConfiguration)
        {
            this.httpClient = signingConfiguration.HttpClient ?? CreateHttpClient();
            this.signingUrl = $"{signingConfiguration.ApiAddress.AbsoluteUri.TrimEnd('/')}/{RelativeUrl}";
            this.signerToken = signingConfiguration.SignerToken;
        }

        public async ValueTask<Signing> GetSigningAsync(CancellationToken cancellationToken = default)
        {
            return await GetAsync(
                string.Empty,
                SigningJsonContext.Default.Signing,
                cancellationToken);
        }

        public async ValueTask<byte[]> GetSigningDocumentAsync(CancellationToken cancellationToken = default)
        {
            using HttpResponseMessage response =
                await SendAsync(HttpMethod.Get, "/document", content: null, cancellationToken);

            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        public async ValueTask<SigningPageAddress> GetSigningPageAsync(CancellationToken cancellationToken = default)
        {
            return await GetAsync(
                "/page",
                SigningJsonContext.Default.SigningPageAddress,
                cancellationToken);
        }

        public async ValueTask<SigningCodeDelivery> PostSigningCodeAsync(CancellationToken cancellationToken = default)
        {
            return await PostAsync(
                "/codes",
                content: null,
                SigningJsonContext.Default.SigningCodeDelivery,
                cancellationToken);
        }

        public async ValueTask<Signing> PostConfirmationAsync(
            SigningCodeForm signingCodeForm,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync(
                "/confirmations",
                JsonContent.Create(signingCodeForm, SigningJsonContext.Default.SigningCodeForm),
                SigningJsonContext.Default.Signing,
                cancellationToken);
        }

        public async ValueTask<Signing> PostSignatureAsync(
            SignatureForm signatureForm,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync(
                "/signatures",
                JsonContent.Create(signatureForm, SigningJsonContext.Default.SignatureForm),
                SigningJsonContext.Default.Signing,
                cancellationToken);
        }

        public async ValueTask<Signing> PostDeclineAsync(
            DeclineForm declineForm,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync(
                "/declines",
                JsonContent.Create(declineForm, SigningJsonContext.Default.DeclineForm),
                SigningJsonContext.Default.Signing,
                cancellationToken);
        }

        private async ValueTask<T> GetAsync<T>(
            string relativeUrl,
            JsonTypeInfo<T> jsonTypeInfo,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage response =
                await SendAsync(HttpMethod.Get, relativeUrl, content: null, cancellationToken);

            return await response.Content.ReadFromJsonAsync(jsonTypeInfo, cancellationToken);
        }

        private async ValueTask<T> PostAsync<T>(
            string relativeUrl,
            HttpContent content,
            JsonTypeInfo<T> jsonTypeInfo,
            CancellationToken cancellationToken)
        {
            using HttpResponseMessage response =
                await SendAsync(HttpMethod.Post, relativeUrl, content, cancellationToken);

            return await response.Content.ReadFromJsonAsync(jsonTypeInfo, cancellationToken);
        }

        // The token goes on each request, so that a shared HttpClient never sends it anywhere else.
        private async ValueTask<HttpResponseMessage> SendAsync(
            HttpMethod method,
            string relativeUrl,
            HttpContent content,
            CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(method, this.signingUrl + relativeUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", this.signerToken);
            request.Content = content;
            HttpResponseMessage response = await this.httpClient.SendAsync(request, cancellationToken);

            return response.EnsureSuccessStatusCode();
        }

        // Never follows a redirect, so a signature is only ever sent to the address that the app was given.
        private static HttpClient CreateHttpClient() =>
            new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
    }
}
