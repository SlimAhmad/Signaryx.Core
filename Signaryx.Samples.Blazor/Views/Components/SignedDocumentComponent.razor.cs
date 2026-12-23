// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews;

namespace Signaryx.Samples.Blazor.Views.Components
{
    public partial class SignedDocumentComponent : ViewComponentBase
    {
        private SignedDocumentView signedDocumentView;
        private string downloadAddress;

        [Inject]
        public ISignedDocumentViewService SignedDocumentViewService { get; set; }

        [Parameter, EditorRequired]
        public AgreementView Agreement { get; set; }

        private async Task CreateAsync() =>
            await RunAsync(async () =>
            {
                this.signedDocumentView =
                    await SignedDocumentViewService.CreateSignedDocumentViewAsync(Agreement);

                this.downloadAddress =
                    $"data:application/pdf;base64,{Convert.ToBase64String(this.signedDocumentView.Content)}";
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
