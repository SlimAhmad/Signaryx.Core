// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Blazor.Services.Views.SignedDocumentViews;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>Creates the signed PDF of a completed signing session, and checks its certificate signatures.</summary>
    public partial class SignedDocumentComponent : ViewComponentBase
    {
        private (Guid TenantId, Guid SigningSessionId)? shownKey;
        private SignedDocumentView signedDocumentView;
        private string downloadAddress;

        [Inject]
        internal ISignedDocumentViewService SignedDocumentViewService { get; set; }

        [Parameter, EditorRequired]
        public Guid TenantId { get; set; }

        [Parameter, EditorRequired]
        public Guid SigningSessionId { get; set; }

        /// <summary>Raised when the signed document is stored, and again each time it is opened.</summary>
        [Parameter]
        public EventCallback<SignedDocumentView> OnCreated { get; set; }

        protected override void OnParametersSet()
        {
            if (this.shownKey != (TenantId, SigningSessionId))
            {
                this.shownKey = (TenantId, SigningSessionId);
                this.signedDocumentView = null;
            }
        }

        private async Task CreateAsync() =>
            await RunAsync(async () =>
            {
                this.signedDocumentView =
                    await SignedDocumentViewService.CreateSignedDocumentViewAsync(
                        TenantId, SigningSessionId);

                this.downloadAddress =
                    $"data:application/pdf;base64,{Convert.ToBase64String(this.signedDocumentView.Content)}";

                await OnCreated.InvokeAsync(this.signedDocumentView);
            });

        private static string FormatTimestamp(bool hasTrustedTimestamp) =>
            hasTrustedTimestamp ? "Confirmed by a timestamp server" : "Not confirmed by a timestamp server";

        private static string FormatStatus(PdfSignatureStatus status)
        {
            return status switch
            {
                PdfSignatureStatus.Valid => "Valid: the PDF has not changed since it was sealed",
                PdfSignatureStatus.Invalid => "Not valid: the PDF changed, or the seal is wrong",
                _ => "Can't be confirmed"
            };
        }
    }
}
