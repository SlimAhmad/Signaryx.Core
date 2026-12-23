// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages.Exceptions;
using Signaryx.Maui.Models.Services.Foundations.Signings.Exceptions;
using Signaryx.Maui.Models.Services.Orchestrations.SigningViews.Exceptions;
using Signaryx.Maui.Models.Views.SigningViews;

namespace Signaryx.Maui.Views.Components
{
    internal partial class SigningComponent
    {
        private void ShowState()
        {
            SigningViewState? state = this.signingView?.State;
            bool hasEverything = this.signingView is not null && IsReadyToUse();

            bool isCodeNeeded =
                state is SigningViewState.ConfirmingCode
                || (state is SigningViewState.Signing && this.isAskingForNewCode);

            bool canSign = hasEverything && state is SigningViewState.Signing && isCodeNeeded is false;
            bool isWithProvider = hasEverything && state is SigningViewState.SigningWithProvider;
            bool hasError = string.IsNullOrEmpty(ErrorText.Text) is false;
            DocumentNameText.Text = this.signingView?.DocumentName;
            StatusText.Text = FindStatus();
            ExpirationText.Text = FindExpiration();
            ExpirationText.IsVisible = ExpirationText.Text is not null;
            LoadingProgress.IsRunning = this.isBusy;
            LoadingProgress.IsVisible = this.isBusy;
            ErrorText.IsVisible = hasError;
            RetryButton.IsVisible = hasError && hasEverything is false;
            ProviderPage.IsVisible = isWithProvider && this.usesBrowser is false;
            DocumentPages.IsVisible = this.isDocumentLoaded && ProviderPage.IsVisible is false;
            DocumentPages.Fields = FindFields();
            CodePanel.IsVisible = hasEverything && isCodeNeeded;
            CodeText.Text = FindCodeText();
            CodeBox.IsVisible = this.codeExpirationDate is not null;
            ConfirmButton.IsVisible = this.codeExpirationDate is not null;
            ConfirmButton.IsEnabled = CanUse(CodeBox);
            SendCodeButton.Text = this.codeExpirationDate is null ? "Send me a code" : "Send me a new code";
            SendCodeButton.IsEnabled = this.isBusy is false;
            SignPanel.IsVisible = canSign && this.isDeclining is false;

            // Disabling the panel would leave the text of the name box gray on Android afterwards.
            SignPanel.InputTransparent = this.isBusy;
            SignButton.IsEnabled = Pad.IsEmpty is false && this.isBusy is false;
            ClearButton.IsEnabled = this.isBusy is false;
            DeclineButton.IsEnabled = this.isBusy is false;
            NewCodeButton.IsEnabled = this.isBusy is false;
            NewCodeButton.IsVisible = this.signingView is { RequiresCode: true };
            DeclinePanel.IsVisible = canSign && this.isDeclining;
            ConfirmDeclineButton.IsEnabled = CanUse(ReasonBox);
            CancelDeclineButton.IsEnabled = this.isBusy is false;
            ProviderPanel.IsVisible = isWithProvider;
            ProviderText.Text = FindProviderText();
            RefreshButton.IsEnabled = this.isBusy is false;
        }

        // Nobody can sign a document that they couldn't read.
        private bool IsReadyToUse()
        {
            return (this.signingView.HasDocument is false || this.isDocumentLoaded)
                && (this.signingView.State is not SigningViewState.SigningWithProvider
                    || BrowserLink.NavigateUri is not null);
        }

        private bool CanUse(Entry entry) =>
            this.isBusy is false && string.IsNullOrWhiteSpace(entry.Text) is false;

        private IReadOnlyList<SigningFieldView> FindFields()
        {
            return this.signingView is { State: SigningViewState.ConfirmingCode or SigningViewState.Signing }
                ? this.signingView.Fields
                : [];
        }

        private string FindStatus()
        {
            return this.signingView switch
            {
                null => this.isBusy ? "Opening the document…" : null,
                { State: SigningViewState.Waiting, HasDocument: false } => "This document isn't ready to sign yet.",

                { State: SigningViewState.Waiting } =>
                    "It isn't your turn to sign yet. You can already read the document.",

                { State: SigningViewState.ConfirmingCode } =>
                    $"{this.signingView.SignerName}, confirm that it's you before you sign.",

                { State: SigningViewState.Signing } =>
                    $"{this.signingView.SignerName}, read the document and then sign it.",

                { State: SigningViewState.SigningWithProvider } =>
                    $"You sign this document with {this.signingView.ProviderName}.",

                { State: SigningViewState.Signed } => "You have signed. Other people still have to sign.",
                { State: SigningViewState.Completed } => "Everyone has signed. This is the signed document.",
                { State: SigningViewState.Declined } => "Someone declined to sign, so this document is closed.",

                { State: SigningViewState.Expired } =>
                    "The time to sign has passed. Ask the sender for a new request.",

                _ => "The sender cancelled this document."
            };
        }

        private string FindExpiration()
        {
            bool isOpen = this.signingView?.State
                is SigningViewState.ConfirmingCode
                or SigningViewState.Signing
                or SigningViewState.SigningWithProvider;

            return isOpen && this.signingView.ExpirationDate is DateTimeOffset expirationDate
                ? EndSentence($"Sign before {expirationDate.LocalDateTime:f}")
                : null;
        }

        private string FindCodeText()
        {
            return this.codeExpirationDate is DateTimeOffset expirationDate
                ? EndSentence($"We sent you a code. It works until {expirationDate.LocalDateTime:t}")
                : "We send you a one-time code to make sure that it's you.";
        }

        // In some languages a time already ends with a full stop, as in "8:30 p.m."
        private static string EndSentence(string sentence) =>
            sentence.EndsWith('.') ? sentence : $"{sentence}.";

        private string FindProviderText()
        {
            string providerName = this.signingView?.ProviderName;

            return this.hasCheckedProvider
                ? $"{providerName} hasn't told us that you signed yet. That can take a moment."
                : $"Sign on the page of {providerName}, and then come back here.";
        }

        private string FindLoadingRefusal() =>
            "We can't open the document. Try again, or ask the sender.";

        private static string FindErrorMessage(Exception exception, Func<string> findRefusal)
        {
            return exception switch
            {
                { InnerException: UnauthorizedSigningException } =>
                    "This link has expired or no longer works. Ask the sender for a new one.",

                { InnerException: NotFoundSigningException } =>
                    "We can't find this document. Ask the sender for a new link.",

                { InnerException: LockedSigningException } =>
                    "Something else changed this document at the same time. Try again.",

                { InnerException: UnreadableDocumentPageException } =>
                    "We can't show this document, so it can't be signed here. Ask the sender for another file.",

                SigningViewOrchestrationDependencyValidationException => findRefusal(),

                SigningViewOrchestrationDependencyException =>
                    "We can't reach the signing service. Check your connection and try again.",

                _ => "Something went wrong. Try again, or ask the sender for help."
            };
        }
    }
}
