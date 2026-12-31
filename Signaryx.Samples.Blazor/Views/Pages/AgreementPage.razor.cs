// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Documents;

namespace Signaryx.Samples.Blazor.Views.Pages
{
    public partial class AgreementPage : ComponentBase
    {
        private AgreementView agreement;
        private SignerView signer;
        private string shownProviderName;
        private int messagesVersion;

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public SampleDocument SampleDocument { get; set; }

        private string ProviderName =>
            new Uri(NavigationManager.Uri).AbsolutePath == "/docuseal" ? "DocuSeal" : null;

        private string Title =>
            ProviderName is null ? "Sign in your own app" : "Sign with DocuSeal";

        protected override void OnParametersSet()
        {
            if (this.shownProviderName != ProviderName)
            {
                this.shownProviderName = ProviderName;
                this.agreement = null;
                this.signer = null;
            }
        }

        private void Open(AgreementView agreementView) =>
            this.agreement = agreementView;

        private void ShowAs(SignerView signerView) =>
            this.signer = signerView;

        // A new key makes the messages component start again, and so read the messages again.
        private void ShowNewMessages() =>
            this.messagesVersion++;

        private void ChangeStatus(SigningSessionStatus status) =>
            this.agreement.Status = status;

        private List<SignerView> CreateSigners()
        {
            return
            [
                new SignerView
                {
                    Name = "Ada Obi",
                    Email = "ada@acme.example",
                    SigningOrder = 1
                },
                new SignerView
                {
                    Name = "Tunde Bello",
                    Email = "tunde@mail.example",
                    SigningOrder = 2,
                    RequiresCode = ProviderName is null
                }
            ];
        }
    }
}
