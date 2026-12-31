// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Blazor.Models.Bases;
using Signaryx.Blazor.Models.Views.SigningViews;
using Signaryx.Blazor.Services.Views.SigningViews;
using Signaryx.Blazor.Views.Bases;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>
    /// Lets one person read a document, and sign or decline it. Confirm who the person is before you show it:
    /// whoever sees it can sign as this participant.
    /// </summary>
    public partial class SigningComponent : ViewComponentBase
    {
        private const long MaximumImageSize = 1024 * 1024;
        private (Guid TenantId, Guid SigningSessionId, Guid ParticipantId)? shownKey;
        private SignaturePad signaturePad;
        private SigningView signingView;
        private DateTimeOffset? codeExpirationDate;
        private Uri signingPage;
        private bool isAskingForCode;
        private bool isShown;
        private string code;
        private string typedName;
        private string declineReason;
        private string uploadedName;
        private byte[] uploadedImage;
        private byte[] content;

        [Inject]
        internal ISigningViewService SigningViewService { get; set; }

        [Parameter, EditorRequired]
        public Guid TenantId { get; set; }

        [Parameter, EditorRequired]
        public Guid SigningSessionId { get; set; }

        [Parameter, EditorRequired]
        public Guid ParticipantId { get; set; }

        /// <summary>Who signs, as the audit trail names them. Their email address if you leave it out.</summary>
        [Parameter]
        public string ActorId { get; set; }

        /// <summary>The person's address on the network, for the audit trail.</summary>
        [Parameter]
        public string IpAddress { get; set; }

        /// <summary>The person's browser, for the audit trail.</summary>
        [Parameter]
        public string UserAgent { get; set; }

        /// <summary>Raised when a one-time code was sent.</summary>
        [Parameter]
        public EventCallback OnCodeSent { get; set; }

        /// <summary>Raised when the person signed or declined.</summary>
        [Parameter]
        public EventCallback<SigningView> OnAnswered { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            if (this.shownKey != (TenantId, SigningSessionId, ParticipantId))
            {
                this.shownKey = (TenantId, SigningSessionId, ParticipantId);
                Reset();

                await RunAsync(async () =>
                    await ShowAsync(await SigningViewService.RetrieveSigningViewAsync(CreateSigningAction())));
            }
        }

        private async Task RefreshAsync() =>
            await RunAsync(async () =>
                await ShowAsync(await SigningViewService.RefreshSigningViewAsync(CreateSigningAction())));

        private async Task FindSigningPageAsync() =>
            await RunAsync(async () =>
                this.signingPage = await SigningViewService.RetrieveSigningPageAsync(CreateSigningAction()));

        private async Task SendCodeAsync() =>
            await RunAsync(async () =>
            {
                this.codeExpirationDate = await SigningViewService.SendCodeAsync(CreateSigningAction());
                await OnCodeSent.InvokeAsync();
            });

        private async Task ConfirmCodeAsync() =>
            await RunAsync(async () =>
            {
                SigningView confirmedSigningView =
                    await SigningViewService.ConfirmCodeAsync(CreateSigningAction(), this.code);

                this.code = null;
                this.codeExpirationDate = null;
                this.isAskingForCode = false;
                await ShowAsync(confirmedSigningView);
            });

        private async Task SignAsync() =>
            await RunAsync(async () =>
            {
                byte[] image = this.uploadedImage ?? await this.signaturePad.ReadImageAsync();
                await AnswerAsync(await SigningViewService.SignAsync(CreateSigningAction(), image));
            });

        private async Task DeclineAsync() =>
            await RunAsync(async () =>
            {
                SigningAction signingAction = CreateSigningAction();
                signingAction.Detail = this.declineReason;
                await AnswerAsync(await SigningViewService.DeclineAsync(signingAction));
            });

        // The answer is recorded by now, so the application hears of it even if the document can't be shown.
        private async ValueTask AnswerAsync(SigningView signingView)
        {
            this.signingView = signingView;
            await OnAnswered.InvokeAsync(signingView);
            await ShowAsync(signingView);
        }

        // Once everyone has signed, the signed PDF takes the place of the document.
        private async ValueTask ShowAsync(SigningView signingView)
        {
            bool isNewDocument = this.content is null || signingView.State is SigningViewState.Completed;
            this.signingView = signingView;

            if (signingView.HasDocument is false)
            {
                this.content = null;
            }
            else if (isNewDocument)
            {
                this.content = await SigningViewService.RetrieveDocumentContentAsync(CreateSigningAction());
            }
        }

        private async Task WriteNameAsync()
        {
            if (this.signaturePad is not null && this.uploadedImage is null)
            {
                await this.signaturePad.WriteTextAsync(this.typedName ?? string.Empty);
            }
        }

        private async Task ClearAsync()
        {
            if (this.uploadedImage is null)
            {
                await this.signaturePad.ClearAsync();
            }

            this.uploadedImage = null;
        }

        private void UseImage(PickedFile pickedFile)
        {
            if (pickedFile.IsTooLarge)
            {
                ShowError($"{pickedFile.Name} is too large. Use a picture of up to 1 MB.");

                return;
            }

            this.uploadedName = pickedFile.Name;
            this.uploadedImage = pickedFile.Content;
        }

        private void AskForCode() =>
            this.isAskingForCode = true;

        // Nobody can sign a document that they couldn't read.
        private void ChangeShown(bool isShown) =>
            this.isShown = isShown;

        private void Reset()
        {
            this.signingView = null;
            this.codeExpirationDate = null;
            this.signingPage = null;
            this.isAskingForCode = false;
            this.isShown = false;
            this.code = null;
            this.typedName = null;
            this.declineReason = null;
            this.uploadedImage = null;
            this.content = null;
        }

        private SigningAction CreateSigningAction()
        {
            return new SigningAction
            {
                TenantId = TenantId,
                SigningSessionId = SigningSessionId,
                ParticipantId = ParticipantId,
                ActorId = string.IsNullOrWhiteSpace(ActorId) ? this.signingView?.SignerEmail : ActorId,
                IpAddress = IpAddress,
                UserAgent = UserAgent
            };
        }

        // The signed document already has the signatures on it.
        private List<PageMark> CreateMarks()
        {
            if (this.signingView.State is SigningViewState.Completed)
            {
                return [];
            }

            return this.signingView.Fields.Select(field => new PageMark
            {
                PageNumber = field.PageNumber,
                Left = field.Left,
                Top = field.Top,
                Width = field.Width,
                Height = field.Height,
                Label = this.signingView.State is SigningViewState.Signed ? "You signed here" : "Sign here"
            }).ToList();
        }

        private static string FormatTitle(SigningView signingView)
        {
            return signingView.State is SigningViewState.Signing
                or SigningViewState.SigningWithProvider
                or SigningViewState.ConfirmingCode
                    ? $"{signingView.SignerName}, please sign {signingView.DocumentName}"
                    : signingView.DocumentName;
        }

        private static string FormatState(SigningViewState state)
        {
            return state switch
            {
                SigningViewState.Signed => "Thank you. Your signature is recorded, and others still have to sign.",
                SigningViewState.Completed => "Everyone signed. This is the signed document.",
                SigningViewState.Declined => "This document was declined, so nobody can sign it any more.",
                SigningViewState.Expired => "The time to sign this document has passed.",
                _ => "The sender withdrew this document."
            };
        }
    }
}
