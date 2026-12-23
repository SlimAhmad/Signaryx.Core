// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using FluentAssertions;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Configurations.Exceptions;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Views.Pages;

namespace Signaryx.Avalonia.Tests.Unit.Views.Pages
{
    public class SigningPageTests
    {
        [AvaloniaFact]
        public async Task ShouldShowSigningOfConfiguredSignerAsync()
        {
            // given
            var signingSource = new TaskCompletionSource<SigningView>();
            var signingPage = new SigningPage();
            signingPage.SigningChanged += (_, signingView) => signingSource.TrySetResult(signingView);
            new Window { Content = signingPage }.Show();

            // when
            signingPage.Configuration = new SigningConfiguration
            {
                ApiAddress = new Uri("https://api.example.com"),
                SignerToken = "some-token",
                HttpClient = new HttpClient(new FakeHandler())
            };

            SigningView actualSigningView =
                await signingSource.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

            // then
            actualSigningView.DocumentName.Should().Be("Offer letter.pdf");
            actualSigningView.State.Should().Be(SigningViewState.Expired);
        }

        [AvaloniaFact]
        public void ShouldShowNothingWithoutConfiguration()
        {
            // given
            var signingPage = new SigningPage();
            signingPage.Configuration = CreateConfiguration("https://api.example.com");

            // when
            signingPage.Configuration = null;

            // then
            signingPage.Content.Should().BeNull();
        }

        [AvaloniaFact]
        public void ShouldRefuseUnsafeConfiguration()
        {
            // given
            var signingPage = new SigningPage();

            // when . then
            Assert.Throws<InvalidSigningConfigurationException>(() =>
                signingPage.Configuration = CreateConfiguration("http://api.example.com"));
        }

        private static SigningConfiguration CreateConfiguration(string apiAddress)
        {
            return new SigningConfiguration
            {
                ApiAddress = new Uri(apiAddress),
                SignerToken = "some-token"
            };
        }

        private class FakeHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                const string json = """{ "documentName": "Offer letter.pdf", "status": "Expired" }""";
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StringContent(json, Encoding.UTF8, "application/json");

                return Task.FromResult(response);
            }
        }
    }
}
