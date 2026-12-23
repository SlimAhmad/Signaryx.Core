// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Samples.Blazor.Models.Bases;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Services.Views.AgreementViews;

namespace Signaryx.Samples.Blazor.Views.Components
{
    public partial class AgreementComponent : ViewComponentBase
    {
        private const double SignatureWidth = 0.3;
        private const double SignatureHeight = 0.06;
        private AgreementView agreementView;
        private SignerView selectedSigner;

        [Inject]
        public IAgreementViewService AgreementViewService { get; set; }

        [Parameter, EditorRequired]
        public string DocumentName { get; set; }

        [Parameter, EditorRequired]
        public byte[] Content { get; set; }

        [Parameter]
        public string ProviderName { get; set; }

        [Parameter]
        public EventCallback<AgreementView> OnSent { get; set; }

        protected override void OnInitialized()
        {
            this.agreementView = new AgreementView
            {
                DocumentName = DocumentName,
                Content = Content,
                ProviderName = ProviderName,

                Signers =
                [
                    new SignerView
                    {
                        Name = "Ada Obi",
                        Email = "ada@acme.example",
                        Role = "Signer",
                        SigningOrder = 1
                    },
                    new SignerView
                    {
                        Name = "Tunde Bello",
                        Email = "tunde@mail.example",
                        Role = "Signer",
                        SigningOrder = 2,
                        RequiresCode = ProviderName is null
                    }
                ]
            };

            this.selectedSigner = this.agreementView.Signers.First();
        }

        private void ChangeDocument(PickedFile pickedFile)
        {
            this.agreementView.DocumentName = pickedFile.Name;
            this.agreementView.Content = pickedFile.Content;
            this.agreementView.Signers.ForEach(signer => signer.PageNumber = 0);
        }

        private void SelectSigner(SignerView signer) =>
            this.selectedSigner = signer;

        private void AddSigner()
        {
            this.selectedSigner = new SignerView
            {
                Role = "Signer",
                SigningOrder = this.agreementView.Signers.Count + 1
            };

            this.agreementView.Signers.Add(this.selectedSigner);
        }

        private void RemoveSigner()
        {
            this.agreementView.Signers.RemoveAt(this.agreementView.Signers.Count - 1);
            this.selectedSigner = this.agreementView.Signers.Last();
        }

        // The click is the middle of the box, which is kept inside the page.
        private void PlaceSignature(PagePoint pagePoint)
        {
            this.selectedSigner.PageNumber = pagePoint.PageNumber;
            this.selectedSigner.Left = Math.Clamp(pagePoint.Left - SignatureWidth / 2, 0, 1 - SignatureWidth);
            this.selectedSigner.Top = Math.Clamp(pagePoint.Top - SignatureHeight / 2, 0, 1 - SignatureHeight);
            this.selectedSigner.Width = SignatureWidth;
            this.selectedSigner.Height = SignatureHeight;
        }

        private async Task SendAsync() =>
            await RunAsync(async () =>
                await OnSent.InvokeAsync(
                    await AgreementViewService.SendAgreementViewAsync(this.agreementView)));

        private List<PageMark> CreateMarks()
        {
            return this.agreementView.Signers.Select((signer, index) =>
                new PageMark
                {
                    PageNumber = signer.PageNumber,
                    Left = signer.Left,
                    Top = signer.Top,
                    Width = signer.Width,
                    Height = signer.Height,
                    Label = signer.Name,
                    ColorIndex = index
                }).ToList();
        }

        private static string FormatOrder(int order) =>
            order switch { 1 => "1st", 2 => "2nd", 3 => "3rd", _ => $"{order}th" };
    }
}
