// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider
    {
        private const int MaximumErrorLength = 300;

        private static readonly JsonSerializerOptions serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // The API key travels in a header that HttpClient would repeat to another host on a redirect.
        private static readonly HttpClient apiClient = CreateHttpClient(allowRedirects: false);
        private static readonly HttpClient downloadClient = CreateHttpClient(allowRedirects: true);

        private static HttpClient CreateHttpClient(bool allowRedirects)
        {
            var handler = new SocketsHttpHandler
            {
                AllowAutoRedirect = allowRedirects,
                PooledConnectionLifetime = TimeSpan.FromMinutes(5)
            };

            return new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
        }

        private static async ValueTask<T> SendAsync<T>(
            DocuSealAccount account,
            HttpMethod method,
            string relativeUrl,
            object body,
            CancellationToken cancellationToken)
        {
            using var request = new HttpRequestMessage(
                method,
                requestUri: $"{account.ApiAddress.TrimEnd('/')}/{relativeUrl}");

            request.Headers.Add("X-Auth-Token", account.ApiKey);

            if (body is not null)
            {
                request.Content = JsonContent.Create(body, body.GetType(), options: serializerOptions);
            }

            using HttpResponseMessage response = await apiClient.SendAsync(request, cancellationToken);
            await ValidateResponseAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<T>(serializerOptions, cancellationToken)
                ?? throw new FailedDocuSealException(message: "DocuSeal returned an empty answer.");
        }

        private static async ValueTask<Stream> DownloadAsync(string url, CancellationToken cancellationToken)
        {
            using HttpResponseMessage response = await downloadClient.GetAsync(url, cancellationToken);
            await ValidateResponseAsync(response, cancellationToken);
            var content = new MemoryStream();
            await response.Content.CopyToAsync(content, cancellationToken);
            content.Position = 0;

            return content;
        }

        private static async ValueTask ValidateResponseAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            bool isRefused = response.StatusCode
                is HttpStatusCode.BadRequest
                or HttpStatusCode.NotFound
                or HttpStatusCode.UnprocessableEntity;

            if (isRefused)
            {
                string error = await response.Content.ReadAsStringAsync(cancellationToken);
                string shortError = error[..Math.Min(error.Length, MaximumErrorLength)];

                throw new InvalidDocuSealRequestException(
                    message: $"DocuSeal refused the request: {shortError}");
            }

            throw new FailedDocuSealException(
                message: $"DocuSeal failed with status code {(int)response.StatusCode}.");
        }
    }
}
