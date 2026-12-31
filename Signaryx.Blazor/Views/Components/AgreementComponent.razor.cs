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
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Blazor.Services.Views.AgreementViews;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>Chooses who signs a PDF, in what order and where, and sends it to them.</summary>
    public partial class AgreementComponent : ViewComponentBase
    {
        private const double SignatureWidth = 0.3;
        private const double SignatureHeight = 0.06;
        private AgreementView agreementView;
        private SignerView selectedSigner;
        private bool isShown;

        [Inject]
        internal IAgreementViewService AgreementViewService { get; set; }

        [Parameter, EditorRequired]
        public Guid TenantId { get; set; }

        /// <summary>The person in your application who sends the document. It goes in the audit trail.</summary>
        [Parameter, EditorRequired]
        public string SenderId { get; set; }

        /// <summary>The PDF to start with. The person can choose another one.</summary>
        [Parameter]
        public string DocumentName { get; set; }

        [Parameter]
        public byte[] Content { get; set; }

        /// <summary>The people to start with. They are copied, and the person can change them.</summary>
        [Parameter]
        public IReadOnlyList<SignerView> Signers { get; set; }

        /// <summary>The signing vendor that collects the signatures, such as DocuSeal. Leave it out to do without.</summary>
        [Parameter]
        public string ProviderName { get; set; }

        [Parameter]
        public int DaysToSign { get; set; } = 7;

        /// <summary>The largest PDF that the person can choose, in bytes.</summary>
        [Parameter]
        public long MaximumDocumentSize { get; set; } = 10 * 1024 * 1024;

        [Parameter]
        public EventCallback<AgreementView> OnSent { get; set; }

        protected override void OnInitialized()
        {
            this.agreementView = new AgreementView
            {
                DocumentName = DocumentName,
                Content = Content,
                Signers = Signers is { Count: > 0 } ? Signers.Select(CopySigner).ToList() : [CreateSigner(order: 1)]
            };

            this.selectedSigner = this.agreementView.Signers.First();
        }

        private void ChangeDocument(PickedFile pickedFile)
        {
            if (pickedFile.IsTooLarge)
            {
                ShowError($"{pickedFile.Name} is too large.");

                return;
            }

            this.isShown = false;
            this.agreementView.DocumentName = pickedFile.Name;
            this.agreementView.Content = pickedFile.Content;
            this.agreementView.Signers.ForEach(signer => signer.PageNumber = 0);
        }

        // Nobody should be asked to sign a document that can't be read.
        private void ChangeShown(bool isShown) =>
            this.isShown = isShown;

        private void SelectSigner(SignerView signer) =>
            this.selectedSigner = signer;

        private void AddSigner()
        {
            this.selectedSigner = CreateSigner(order: this.agreementView.Signers.Count + 1);
            this.agreementView.Signers.Add(this.selectedSigner);
        }

        private void RemoveSigner()
        {
            this.agreementView.Signers.RemoveAt(this.agreementView.Signers.Count - 1);
            this.selectedSigner = this.agreementView.Signers.Last();
        }

        // The click is the middle of the box, which is kept inside the page. A resized box keeps its size.
        private void PlaceSignature(PagePoint pagePoint)
        {
            bool isPlaced = this.selectedSigner.PageNumber > 0;
            double width = isPlaced ? this.selectedSigner.Width : SignatureWidth;
            double height = isPlaced ? this.selectedSigner.Height : SignatureHeight;
            this.selectedSigner.PageNumber = pagePoint.PageNumber;
            this.selectedSigner.Left = Math.Clamp(pagePoint.Left - width / 2, 0, 1 - width);
            this.selectedSigner.Top = Math.Clamp(pagePoint.Top - height / 2, 0, 1 - height);
            this.selectedSigner.Width = width;
            this.selectedSigner.Height = height;
        }

        private void ChangeSignature(PageMark pageMark)
        {
            this.selectedSigner = this.agreementView.Signers[pageMark.Index];
            this.selectedSigner.Left = pageMark.Left;
            this.selectedSigner.Top = pageMark.Top;
            this.selectedSigner.Width = pageMark.Width;
            this.selectedSigner.Height = pageMark.Height;
        }

        private async Task SendAsync() =>
            await RunAsync(async () =>
            {
                this.agreementView.TenantId = TenantId;
                this.agreementView.SenderId = SenderId;
                this.agreementView.ProviderName = string.IsNullOrEmpty(ProviderName) ? null : ProviderName;
                this.agreementView.DaysToSign = DaysToSign;

                await OnSent.InvokeAsync(
                    await AgreementViewService.SendAgreementViewAsync(this.agreementView));
            });

        private List<PageMark> CreateMarks()
        {
            return this.agreementView.Signers.Select((signer, index) =>
                new PageMark
                {
                    Index = index,
                    PageNumber = signer.PageNumber,
                    Left = signer.Left,
                    Top = signer.Top,
                    Width = signer.Width,
                    Height = signer.Height,
                    Label = signer.Name
                }).ToList();
        }

        // The application may start with signers whose numbers have gaps.
        private IEnumerable<int> FindOrders()
        {
            int lastOrder = this.agreementView.Signers.Max(signer => signer.SigningOrder);

            return Enumerable.Range(start: 1, count: Math.Max(lastOrder, this.agreementView.Signers.Count));
        }

        private static SignerView CreateSigner(int order)
        {
            return new SignerView
            {
                Role = "Signer",
                SigningOrder = order
            };
        }

        private static SignerView CopySigner(SignerView signer)
        {
            return new SignerView
            {
                Name = signer.Name,
                Email = signer.Email,
                Role = string.IsNullOrWhiteSpace(signer.Role) ? "Signer" : signer.Role,
                SigningOrder = Math.Max(signer.SigningOrder, 1),
                RequiresCode = signer.RequiresCode,
                PageNumber = signer.PageNumber,
                Left = signer.Left,
                Top = signer.Top,
                Width = signer.Width,
                Height = signer.Height
            };
        }

        private static string FormatOrder(int order) =>
            order switch { 1 => "1st", 2 => "2nd", 3 => "3rd", _ => $"{order}th" };
    }
}
