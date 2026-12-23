// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Bases;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;
using Signaryx.Samples.Blazor.Services.Views.SigningViews;
using Signaryx.Samples.Blazor.Views.Bases;

namespace Signaryx.Samples.Blazor.Views.Components
{
    public partial class SigningComponent : ViewComponentBase
    {
        private SignatureCanvasBase signatureCanvas;
        private DateTimeOffset? codeExpirationDate;
        private bool isTurn;
        private bool isConfirmed;
        private bool isAnswered;
        private string code;
        private string typedName;
        private string declineReason;
        private string uploadedName;
        private byte[] uploadedImage;

        [Inject]
        public ISigningViewService SigningViewService { get; set; }

        [Parameter, EditorRequired]
        public AgreementView Agreement { get; set; }

        [Parameter, EditorRequired]
        public SignerView Signer { get; set; }

        /// <summary>Raised when a code was sent, so that the page can show the message.</summary>
        [Parameter]
        public EventCallback OnCodeSent { get; set; }

        [Parameter]
        public EventCallback<SigningSessionStatus> OnAnswered { get; set; }

        protected override async Task OnInitializedAsync() =>
            await CheckTurnAsync();

        private async Task CheckTurnAsync() =>
            await RunAsync(async () =>
                this.isTurn = await SigningViewService.IsTurnAsync(CreateSigningView()));

        private async Task SendCodeAsync() =>
            await RunAsync(async () =>
            {
                this.codeExpirationDate = await SigningViewService.SendCodeAsync(CreateSigningView());
                await OnCodeSent.InvokeAsync();
            });

        private async Task ConfirmCodeAsync() =>
            await RunAsync(async () =>
                this.isConfirmed = await SigningViewService.ConfirmCodeAsync(CreateSigningView()));

        private async Task SignAsync() =>
            await RunAsync(async () =>
            {
                SigningView signingView = CreateSigningView();
                signingView.DeclineReason = null;
                signingView.SignatureImage = this.uploadedImage ?? await this.signatureCanvas.ReadImageAsync();
                SigningSessionStatus status = await SigningViewService.SignAsync(signingView);
                this.isAnswered = true;
                await OnAnswered.InvokeAsync(status);
            });

        private async Task DeclineAsync() =>
            await RunAsync(async () =>
            {
                SigningSessionStatus status = await SigningViewService.DeclineAsync(CreateSigningView());
                this.isAnswered = true;
                await OnAnswered.InvokeAsync(status);
            });

        private async Task WriteNameAsync()
        {
            if (this.signatureCanvas is not null)
            {
                await this.signatureCanvas.WriteTextAsync(this.typedName ?? string.Empty);
            }
        }

        private async Task ClearAsync()
        {
            if (this.uploadedImage is null)
            {
                await this.signatureCanvas.ClearAsync();
            }

            this.uploadedImage = null;
        }

        private void UseImage(PickedFile pickedFile)
        {
            this.uploadedName = pickedFile.Name;
            this.uploadedImage = pickedFile.Content;
        }

        private SigningView CreateSigningView()
        {
            return new SigningView
            {
                AgreementId = Agreement.Id,
                SignerId = Signer.Id,
                SignerEmail = Signer.Email,
                Code = this.code,
                DeclineReason = this.declineReason
            };
        }

        private List<PageMark> CreateMarks()
        {
            return
            [
                new PageMark
                {
                    Index = Agreement.Signers.IndexOf(Signer),
                    PageNumber = Signer.PageNumber,
                    Left = Signer.Left,
                    Top = Signer.Top,
                    Width = Signer.Width,
                    Height = Signer.Height,
                    Label = "Sign here"
                }
            ];
        }
    }
}
