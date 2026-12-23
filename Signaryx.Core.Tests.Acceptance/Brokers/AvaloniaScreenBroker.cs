// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Views.Pages;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    // The signing screen as a person uses it, in a window that isn't shown.
    public sealed class AvaloniaScreenBroker : IScreenBroker
    {
        // Every call has to see the same window, so the calls share one application.
        private static readonly Lazy<HeadlessUnitTestSession> session =
            new(() => HeadlessUnitTestSession.StartNew(
                typeof(AvaloniaScreenApplication), AvaloniaTestIsolationLevel.PerAssembly));

        private Window window;
        private SigningViewState? state;

        public async ValueTask OpenAsync(Uri apiAddress, string signerToken, CancellationToken cancellationToken)
        {
            await RunAsync(() =>
            {
                var signingPage = new SigningPage();
                signingPage.SigningChanged += (_, signingView) => this.state = signingView.State;

                signingPage.Configuration = new SigningConfiguration
                {
                    ApiAddress = apiAddress,
                    SignerToken = signerToken,
                    UsesBrowser = true
                };

                this.window = new Window { Width = 800, Height = 1000, Content = signingPage };
                this.window.Show();
            }, cancellationToken);
        }

        public async ValueTask ClickAsync(string name, CancellationToken cancellationToken)
        {
            await WaitForAsync(() => Find(name) is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true }, name);
            await RunAsync(() => Find(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)), cancellationToken);
        }

        public async ValueTask TypeAsync(string name, string text, CancellationToken cancellationToken)
        {
            await WaitForAsync(() => Find(name) is { IsEffectivelyVisible: true }, name);
            await RunAsync(() => ((TextBox)Find(name)).Text = text, cancellationToken);
        }

        public async ValueTask WaitForStateAsync(string expectedState) =>
            await WaitForAsync(() => this.state.ToString() == expectedState, expectedState);

        public async ValueTask CloseAsync(CancellationToken cancellationToken) =>
            await RunAsync(() => this.window.Close(), cancellationToken);

        private Control Find(string name)
        {
            return this.window.GetVisualDescendants().OfType<Control>()
                .SingleOrDefault(control => control.Name == name);
        }

        private static async ValueTask WaitForAsync(Func<bool> isReached, string description)
        {
            DateTimeOffset deadline = DateTimeOffset.UtcNow.AddSeconds(30);

            while (await session.Value.Dispatch(isReached, CancellationToken.None) is false)
            {
                if (DateTimeOffset.UtcNow > deadline)
                {
                    throw new TimeoutException($"The screen didn't reach {description}.");
                }

                await Task.Delay(millisecondsDelay: 50);
            }
        }

        private static async ValueTask RunAsync(Action action, CancellationToken cancellationToken) =>
            await session.Value.Dispatch(action, cancellationToken);
    }
}
