// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Views.SigningViews;

namespace Signaryx.Avalonia.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        private static readonly Uri providerAddress = new Uri("https://docuseal.com/s/some-page");

        [AvaloniaFact]
        public void ShouldOfferTheBrowserIfDeviceHasNoWebView()
        {
            // given
            SetupSigningPage();

            // when
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");

            // then
            Find<TextBlock>("StatusText").Text.Should().Be("You sign this document with DocuSeal.");
            Find<HyperlinkButton>("BrowserLink").NavigateUri.Should().Be(providerAddress);
            IsShown("DocumentPages").Should().BeTrue();
            IsShown("ProviderPage").Should().BeFalse();
            IsShown("SignPanel").Should().BeFalse();
            IsShown("DeclineButton").Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldCheckAgainWhenPersonHasSigned()
        {
            // given
            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");
            SetupSigningView(CreateSigningView(SigningViewState.Signed, providerName: "DocuSeal"));

            // when
            Click("RefreshButton");

            // then
            Find<TextBlock>("StatusText").Text.Should().Be("You have signed. Other people still have to sign.");
            IsShown("ProviderPanel").Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldSayThatProviderHasNotAnsweredYet()
        {
            // given
            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");

            // when
            Click("RefreshButton");

            // then
            Find<TextBlock>("ProviderText").Text.Should().Be(
                "DocuSeal hasn't told us that you signed yet. That can take a moment.");

            // The page stays as it is, because the person may still be using it.
            this.serviceMock.Verify(service =>
                service.RetrieveSigningPageAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [AvaloniaFact]
        public void ShouldCheckAgainWhenPersonReturnsToTheApp()
        {
            // given
            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");
            SetupSigningView(CreateSigningView(SigningViewState.Completed, providerName: "DocuSeal"));
            var otherWindow = new Window();
            otherWindow.Show();
            otherWindow.Activate();
            Update();

            // when
            this.window.Activate();
            Update();

            // then
            this.raisedStates.Should().EndWith(SigningViewState.Completed);
        }

        private void SetupSigningPage()
        {
            this.serviceMock.Setup(service =>
                service.RetrieveSigningPageAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(providerAddress);
        }
    }
}
