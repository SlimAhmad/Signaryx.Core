// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Samples.Blazor.Models.Documents;
using Signaryx.Samples.Blazor.Services.Views.DocumentViews;

namespace Signaryx.Samples.Blazor.Views.Pages
{
    public partial class ApprovalPage : ComponentBase
    {
        private const string ApproverId = "ngozi@acme.example";
        private Guid signatureIdentityId;
        private Guid? documentId;

        [Inject]
        public IDocumentViewService DocumentViewService { get; set; }

        [Inject]
        public SampleDocument SampleDocument { get; set; }

        private async Task OpenDocumentAsync(SavedSignatureView savedSignatureView)
        {
            this.signatureIdentityId = savedSignatureView.Id;
            this.documentId = await DocumentViewService.AddSampleDocumentAsync(SampleDocument);
        }
    }
}
