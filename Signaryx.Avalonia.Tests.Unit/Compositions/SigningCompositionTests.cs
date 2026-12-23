// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Avalonia.Compositions;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Configurations.Exceptions;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Services.Orchestrations.SigningViews;

namespace Signaryx.Avalonia.Tests.Unit.Compositions
{
    public class SigningCompositionTests
    {
        private const string SigningUrl = "https://api.example.com/app/api/signaryx/v1/signings/current";

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        [Theory]
        [InlineData("https://api.example.com/app")]
        [InlineData("https://api.example.com/app/")]
        public async Task ShouldSendEveryRequestWithSignerTokenAsync(string apiAddress)
        {
            // given
            var fakeHandler = new FakeHandler();
            var httpClient = new HttpClient(fakeHandler);

            ISigningViewOrchestrationService service = SigningComposition.Compose(
                new SigningConfiguration
                {
                    ApiAddress = new Uri(apiAddress),
                    SignerToken = "some-token",
                    HttpClient = httpClient
                });

            // when
            SigningView actualSigningView = await service.RetrieveSigningViewAsync(TestToken);
            await service.AddSigningCodeAsync(TestToken);
            await service.ConfirmSigningCodeAsync("123456", TestToken);
            await service.SignDocumentAsync([1, 2, 3], TestToken);
            await service.DeclineDocumentAsync("Wrong salary", TestToken);
            await service.RetrieveSigningPageAsync(TestToken);

            // then
            actualSigningView.DocumentName.Should().Be("Offer letter.pdf");
            actualSigningView.State.Should().Be(SigningViewState.Signed);

            fakeHandler.Requests.Should().Equal(
                $"GET {SigningUrl} Bearer some-token ",
                $"POST {SigningUrl}/codes Bearer some-token ",
                $"POST {SigningUrl}/confirmations Bearer some-token {{\"code\":\"123456\"}}",
                $"POST {SigningUrl}/signatures Bearer some-token {{\"image\":\"AQID\"}}",
                $"POST {SigningUrl}/declines Bearer some-token {{\"reason\":\"Wrong salary\"}}",
                $"GET {SigningUrl}/page Bearer some-token ");

            httpClient.DefaultRequestHeaders.Should().BeEmpty();
        }

        [Theory]
        [InlineData(null, "some-token")]
        [InlineData("/api", "some-token")]
        [InlineData("http://api.example.com", "some-token")]
        [InlineData("https://api.example.com", null)]
        [InlineData("https://api.example.com", " ")]
        public void ShouldThrowExceptionIfConfigurationIsInvalid(string apiAddress, string signerToken)
        {
            // given
            var signingConfiguration = new SigningConfiguration
            {
                ApiAddress = apiAddress is null ? null : new Uri(apiAddress, UriKind.RelativeOrAbsolute),
                SignerToken = signerToken
            };

            // when . then
            Assert.Throws<InvalidSigningConfigurationException>(
                () => SigningComposition.Compose(signingConfiguration));
        }

        [Fact]
        public void ShouldAcceptApiOnThisDevice()
        {
            // given
            var signingConfiguration = new SigningConfiguration
            {
                ApiAddress = new Uri("http://localhost:5000"),
                SignerToken = "some-token"
            };

            // when . then
            SigningComposition.Compose(signingConfiguration).Should().NotBeNull();
        }

        private class FakeHandler : HttpMessageHandler
        {
            public List<string> Requests { get; } = [];

            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                string body = request.Content is null
                    ? string.Empty
                    : await request.Content.ReadAsStringAsync(cancellationToken);

                Requests.Add($"{request.Method} {request.RequestUri} {request.Headers.Authorization} {body}");

                string json = request.RequestUri.AbsolutePath switch
                {
                    string path when path.EndsWith("/codes") => """{ "expirationDate": "2030-01-01T00:00:00Z" }""",
                    string path when path.EndsWith("/page") => """{ "address": "https://example.com/s/some-page" }""",

                    _ => """
                        {
                          "documentName": "Offer letter.pdf",
                          "status": "InProgress",
                          "signerStatus": "Signed",
                          "somethingNew": true
                        }
                        """
                };

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            }
        }
    }
}
