// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Moq;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Views.Bases;

namespace Signaryx.Maui.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        private static readonly Uri providerAddress = new Uri("https://docuseal.com/s/some-page");

        [Fact]
        public void ShouldOfferTheBrowserToSignWithProvider()
        {
            // given
            SetupSigningPage();

            // when
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");

            // then
            Find<Label>("StatusText").Text.Should().Be("You sign this document with DocuSeal.");
            Find<LinkBase>("BrowserLink").NavigateUri.Should().Be(providerAddress);
            IsShown("DocumentPages").Should().BeTrue();
            IsShown("ProviderPage").Should().BeFalse();
            IsShown("SignPanel").Should().BeFalse();
            IsShown("DeclineButton").Should().BeFalse();
        }

        [Fact]
        public void ShouldCheckAgainWhenPersonHasSigned()
        {
            // given
            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");
            SetupSigningView(CreateSigningView(SigningViewState.Signed, providerName: "DocuSeal"));

            // when
            Click("RefreshButton");

            // then
            Find<Label>("StatusText").Text.Should().Be("You have signed. Other people still have to sign.");
            IsShown("ProviderPanel").Should().BeFalse();
        }

        [Fact]
        public void ShouldSayThatProviderHasNotAnsweredYet()
        {
            // given
            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");

            // when
            Click("RefreshButton");

            // then
            Find<Label>("ProviderText").Text.Should().Be(
                "DocuSeal hasn't told us that you signed yet. That can take a moment.");

            // The page stays as it is, because the person may still be using it.
            this.serviceMock.Verify(service =>
                service.RetrieveSigningPageAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldCheckAgainWhenPersonReturnsToTheApp()
        {
            // given
            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");
            SetupSigningView(CreateSigningView(SigningViewState.Completed, providerName: "DocuSeal"));

            // when
            ((IWindow)this.window).Activated();

            // then
            this.raisedStates.Should().EndWith(SigningViewState.Completed);
        }

        [Fact]
        public void ShouldOpenThePageInTheBrowser()
        {
            // given
            var browserMock = new Mock<IBrowser>();

            browserMock.Setup(browser =>
                browser.OpenAsync(providerAddress, It.IsAny<BrowserLaunchOptions>()))
                    .ReturnsAsync(true);

            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");
            Find<LinkBase>("BrowserLink").Browser = browserMock.Object;

            // when
            Click("BrowserLink");

            // then
            IsShown("ErrorText").Should().BeFalse();

            browserMock.Verify(browser =>
                browser.OpenAsync(providerAddress, It.IsAny<BrowserLaunchOptions>()),
                    Times.Once);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ShouldSayThatTheBrowserDoesNotOpen(bool isFailing)
        {
            // given
            var browserMock = new Mock<IBrowser>();

            browserMock.Setup(browser =>
                browser.OpenAsync(providerAddress, It.IsAny<BrowserLaunchOptions>()))
                    .Returns(() => isFailing
                        ? Task.FromException<bool>(new NotSupportedException())
                        : Task.FromResult(false));

            SetupSigningPage();
            RenderState(SigningViewState.SigningWithProvider, providerName: "DocuSeal");
            Find<LinkBase>("BrowserLink").Browser = browserMock.Object;

            // when
            Click("BrowserLink");

            // then
            Find<Label>("ErrorText").Text.Should().Be("We can't open the browser on this device.");
        }

        [Fact]
        public void ShouldShowThePageInsideTheApp()
        {
            // given
            SetupSigningPage();
            SetupSigningView(CreateSigningView(SigningViewState.SigningWithProvider, providerName: "DocuSeal"));

            // when
            Render(usesBrowser: false);

            // then
            Find<WebPageBase>("ProviderPage").Address.Should().Be(providerAddress);
            IsShown("ProviderPage").Should().BeTrue();
            IsShown("DocumentPages").Should().BeFalse();
        }

        private void SetupSigningPage()
        {
            this.serviceMock.Setup(service =>
                service.RetrieveSigningPageAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(providerAddress);
        }
    }
}
