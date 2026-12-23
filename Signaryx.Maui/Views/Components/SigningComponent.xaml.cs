// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Services.Orchestrations.SigningViews;
using Signaryx.Maui.Views.Bases;

namespace Signaryx.Maui.Views.Components
{
    internal partial class SigningComponent : ContentView
    {
        private readonly ISigningViewOrchestrationService signingViewOrchestrationService;
        private readonly bool usesBrowser;
        private readonly KeyboardSpace keyboardSpace = new();
        private CancellationTokenSource cancellationTokenSource = new();
        private Window usedWindow;
        private SigningView signingView;
        private DateTimeOffset? codeExpirationDate;
        private bool isAskingForNewCode;
        private bool isDeclining;
        private bool isBusy;
        private bool isDocumentLoaded;
        private bool hasCheckedProvider;

        public SigningComponent(
            ISigningViewOrchestrationService signingViewOrchestrationService,
            bool usesBrowser = false)
        {
            this.signingViewOrchestrationService = signingViewOrchestrationService;
            this.usesBrowser = usesBrowser;
            InitializeComponent();
            RetryButton.Clicked += async (_, _) => await LoadAsync();
            SendCodeButton.Clicked += async (_, _) => await SendCodeAsync();
            NewCodeButton.Clicked += async (_, _) => await SendCodeAsync();
            ConfirmButton.Clicked += async (_, _) => await ConfirmCodeAsync();
            SignButton.Clicked += async (_, _) => await SignAsync();
            ConfirmDeclineButton.Clicked += async (_, _) => await DeclineAsync();
            RefreshButton.Clicked += async (_, _) => await CheckProviderAsync();
            ClearButton.Clicked += (_, _) => ClearSignature();
            DeclineButton.Clicked += (_, _) => ShowDeclining(isDeclining: true);
            CancelDeclineButton.Clicked += (_, _) => ShowDeclining(isDeclining: false);
            Pad.SignatureChanged += (_, _) => ShowState();
            CodeBox.TextChanged += (_, _) => ShowState();
            ReasonBox.TextChanged += (_, _) => ShowState();
            NameBox.TextChanged += (_, _) => WriteName();
            BrowserLink.Clicked += async (_, _) => await OpenBrowserAsync();
        }

        /// <summary>Raised when the signing was loaded, or when the person or the API changed it.</summary>
        public event EventHandler<SigningView> SigningChanged;

        protected override void OnPropertyChanged(string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == nameof(Window))
            {
                UseWindow();
            }
        }

        // A component has a window from the moment that its page is shown, until the person leaves the page.
        private async void UseWindow()
        {
            StopWork();
            this.usedWindow = Window;

            if (this.usedWindow is not null)
            {
                this.cancellationTokenSource = new CancellationTokenSource();
                this.usedWindow.Activated += OnReturned;
                this.usedWindow.Destroying += OnClosed;
                this.keyboardSpace.Start(Application.Current);
                await LoadAsync();
            }
        }

        private void OnClosed(object sender, EventArgs e) =>
            StopWork();

        private void StopWork()
        {
            this.cancellationTokenSource.Cancel();
            this.keyboardSpace.Stop();
            this.isBusy = false;

            if (this.usedWindow is not null)
            {
                this.usedWindow.Activated -= OnReturned;
                this.usedWindow.Destroying -= OnClosed;
                this.usedWindow = null;
            }
        }

        private async void OnReturned(object sender, EventArgs e)
        {
            if (this.signingView?.State is SigningViewState.SigningWithProvider)
            {
                await RunAsync(LoadSigningAsync, FindLoadingRefusal);
            }
        }

        private async Task LoadAsync() =>
            await RunAsync(LoadSigningAsync, FindLoadingRefusal);

        private async Task CheckProviderAsync()
        {
            this.hasCheckedProvider = true;
            await LoadAsync();
        }

        private async Task SendCodeAsync()
        {
            await RunAsync(async cancellationToken =>
            {
                this.codeExpirationDate =
                    await this.signingViewOrchestrationService.AddSigningCodeAsync(cancellationToken);

                this.isAskingForNewCode = true;
                CodeBox.Text = string.Empty;
            }, () => "We can't send a code now. Wait a minute and try again.");
        }

        private async Task ConfirmCodeAsync()
        {
            await RunAsync(async cancellationToken =>
            {
                SigningView confirmedView =
                    await this.signingViewOrchestrationService.ConfirmSigningCodeAsync(
                        CodeBox.Text.Trim(), cancellationToken);

                this.isAskingForNewCode = false;
                this.codeExpirationDate = null;
                await UseSigningViewAsync(confirmedView, cancellationToken);
            }, () => "That code isn't right, or it no longer works. Check it, or ask for a new one.");
        }

        private async Task SignAsync()
        {
            await RunAsync(async cancellationToken =>
            {
                SigningView signedView =
                    await this.signingViewOrchestrationService.SignDocumentAsync(Pad.ToPng(), cancellationToken);

                await UseSigningViewAsync(signedView, cancellationToken);
            }, () => this.signingView.RequiresCode
                ? "We couldn't accept your signature. If you confirmed your code a while ago, ask for a new one."
                : "We couldn't accept your signature. Try again.");
        }

        private async Task DeclineAsync()
        {
            await RunAsync(async cancellationToken =>
            {
                SigningView declinedView =
                    await this.signingViewOrchestrationService.DeclineDocumentAsync(
                        ReasonBox.Text.Trim(), cancellationToken);

                this.isDeclining = false;
                await UseSigningViewAsync(declinedView, cancellationToken);
            }, () => "We couldn't record that you declined. Try again.");
        }

        private async Task LoadSigningAsync(CancellationToken cancellationToken)
        {
            SigningView loadedView =
                await this.signingViewOrchestrationService.RetrieveSigningViewAsync(cancellationToken);

            await UseSigningViewAsync(loadedView, cancellationToken);
        }

        private async Task UseSigningViewAsync(SigningView newView, CancellationToken cancellationToken)
        {
            bool isJustCompleted =
                newView.State is SigningViewState.Completed
                && this.signingView?.State is not SigningViewState.Completed;

            // The signed document is another file than the one that people read before.
            if (isJustCompleted || newView.HasDocument is false)
            {
                this.isDocumentLoaded = false;
                DocumentPages.Pages = [];
            }

            bool isChanged = newView.State != this.signingView?.State;
            this.signingView = newView;
            ShowState();

            if (isChanged)
            {
                SigningChanged?.Invoke(this, newView);
            }

            if (newView.HasDocument && this.isDocumentLoaded is false)
            {
                DocumentPages.Pages =
                    await this.signingViewOrchestrationService.RetrieveDocumentPagesAsync(cancellationToken);

                this.isDocumentLoaded = true;
            }

            await UseProviderPageAsync(cancellationToken);
        }

        private async Task UseProviderPageAsync(CancellationToken cancellationToken)
        {
            if (this.signingView.State is not SigningViewState.SigningWithProvider)
            {
                ProviderPage.Address = null;
                BrowserLink.NavigateUri = null;
            }
            else if (BrowserLink.NavigateUri is null)
            {
                Uri address =
                    await this.signingViewOrchestrationService.RetrieveSigningPageAsync(cancellationToken);

                BrowserLink.NavigateUri = address;
                ProviderPage.Address = this.usesBrowser ? null : address;
            }
        }

        private async Task OpenBrowserAsync()
        {
            bool isOpened;

            try
            {
                isOpened = await BrowserLink.OpenAsync();
            }
            catch (Exception)
            {
                isOpened = false;
            }

            ErrorText.Text = isOpened ? null : "We can't open the browser on this device.";
            ShowState();
        }

        // On a small screen the keyboard leaves no room for the text that says how it went.
        private async Task CloseKeyboardAsync(CancellationToken cancellationToken)
        {
            foreach (TextBoxBase textBox in new[] { CodeBox, NameBox, ReasonBox })
            {
                if (textBox.IsSoftInputShowing())
                {
                    await textBox.HideSoftInputAsync(cancellationToken);
                }
            }
        }

        private void WriteName()
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) is false)
            {
                Pad.WriteName(NameBox.Text);
            }
        }

        private void ClearSignature()
        {
            NameBox.Text = string.Empty;
            Pad.Clear();
        }

        private void ShowDeclining(bool isDeclining)
        {
            this.isDeclining = isDeclining;
            ShowState();
        }

        private async Task RunAsync(Func<CancellationToken, Task> action, Func<string> findRefusal)
        {
            if (this.isBusy)
            {
                return;
            }

            CancellationToken cancellationToken = this.cancellationTokenSource.Token;
            this.isBusy = true;
            ErrorText.Text = null;
            ShowState();

            try
            {
                await CloseKeyboardAsync(cancellationToken);
                await action(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // The screen was closed, so nobody waits for the answer.
            }
            catch (Exception exception)
            {
                ErrorText.Text = FindErrorMessage(exception, findRefusal);
            }
            finally
            {
                // After the screen was closed, it may already be busy with new work.
                if (cancellationToken.IsCancellationRequested is false)
                {
                    this.isBusy = false;
                    ShowState();
                }
            }
        }
    }
}
