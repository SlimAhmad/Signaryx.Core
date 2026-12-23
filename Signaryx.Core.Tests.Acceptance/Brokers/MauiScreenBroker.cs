// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Configurations;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Views.Pages;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    // MAUI without a device: its controls work, but nothing draws them.
    public sealed class MauiScreenBroker : IScreenBroker
    {
        // Stands in for the main thread of a device, so that only one thing at a time touches the screen.
        private readonly TaskFactory mainThread =
            new(new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler);

        private Window window;
        private SigningViewState? state;

        public async ValueTask OpenAsync(Uri apiAddress, string signerToken, CancellationToken cancellationToken)
        {
            await this.mainThread.StartNew(() =>
            {
                var signingPage = new SigningPage();
                signingPage.SigningChanged += (_, signingView) => this.state = signingView.State;

                signingPage.Configuration = new SigningConfiguration
                {
                    ApiAddress = apiAddress,
                    SignerToken = signerToken,
                    UsesBrowser = true
                };

                this.window = new Window(signingPage);
            }, cancellationToken);
        }

        public async ValueTask ClickAsync(string name, CancellationToken cancellationToken)
        {
            await WaitForAsync(() => IsShown(name) && Find(name).IsEnabled, name);
            await this.mainThread.StartNew(() => ((Button)Find(name)).SendClicked(), cancellationToken);
        }

        public async ValueTask TypeAsync(string name, string text, CancellationToken cancellationToken)
        {
            await WaitForAsync(() => IsShown(name), name);
            await this.mainThread.StartNew(() => ((Entry)Find(name)).Text = text, cancellationToken);
        }

        public async ValueTask WaitForStateAsync(string expectedState) =>
            await WaitForAsync(() => this.state.ToString() == expectedState, expectedState);

        public async ValueTask CloseAsync(CancellationToken cancellationToken) =>
            await this.mainThread.StartNew(() => ((IWindow)this.window).Destroying(), cancellationToken);

        private VisualElement Find(string name) =>
            ((ContentPage)this.window.Page).Content.FindByName<VisualElement>(name);

        private bool IsShown(string name)
        {
            Element element = Find(name);

            while (element is VisualElement { IsVisible: true })
            {
                element = element.Parent;
            }

            return element is Window;
        }

        private async ValueTask WaitForAsync(Func<bool> isReached, string description)
        {
            DateTimeOffset deadline = DateTimeOffset.UtcNow.AddSeconds(30);

            while (await this.mainThread.StartNew(isReached) is false)
            {
                if (DateTimeOffset.UtcNow > deadline)
                {
                    throw new TimeoutException($"The screen didn't reach {description}.");
                }

                await Task.Delay(millisecondsDelay: 50);
            }
        }
    }
}
