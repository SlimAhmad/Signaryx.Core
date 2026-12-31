// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Blazor.Models.Bases;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Blazor.Services.Views.SavedSignatureViews;
using Signaryx.Blazor.Views.Bases;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>Saves a person's signature, so that they can approve documents with it later.</summary>
    public partial class SavedSignatureComponent : ViewComponentBase
    {
        private const long MaximumImageSize = 1024 * 1024;
        private SignaturePad signaturePad;
        private string name;
        private string title;
        private string uploadedName;
        private byte[] uploadedImage;

        [Inject]
        internal ISavedSignatureViewService SavedSignatureViewService { get; set; }

        [Parameter, EditorRequired]
        public Guid TenantId { get; set; }

        /// <summary>The person in your application whose signature it is. Confirm who they are first.</summary>
        [Parameter, EditorRequired]
        public string UserId { get; set; }

        /// <summary>The name to start with.</summary>
        [Parameter]
        public string Name { get; set; }

        /// <summary>The job title to start with.</summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>Raised when the signature is saved. Keep its Id, because approvals need it.</summary>
        [Parameter]
        public EventCallback<SavedSignatureView> OnSaved { get; set; }

        protected override void OnInitialized()
        {
            this.name = Name;
            this.title = Title;
        }

        private async Task SaveAsync() =>
            await RunAsync(async () =>
            {
                var savedSignatureView = new SavedSignatureView
                {
                    TenantId = TenantId,
                    UserId = UserId,
                    Name = this.name,
                    Title = this.title,
                    Image = this.uploadedImage ?? await this.signaturePad.ReadImageAsync()
                };

                await OnSaved.InvokeAsync(
                    await SavedSignatureViewService.AddSavedSignatureViewAsync(savedSignatureView));
            });

        private async Task WriteNameAsync()
        {
            if (this.uploadedImage is null)
            {
                await this.signaturePad.WriteTextAsync(this.name ?? string.Empty);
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
    }
}
