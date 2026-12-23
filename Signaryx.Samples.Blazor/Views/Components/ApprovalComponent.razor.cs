// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Samples.Blazor.Models.Bases;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Services.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Views.Bases;

namespace Signaryx.Samples.Blazor.Views.Components
{
    public partial class ApprovalComponent : ViewComponentBase
    {
        private const double SignatureWidth = 0.3;
        private const double SignatureHeight = 0.06;
        private SignatureCanvasBase signatureCanvas;
        private ApprovalView approvalView;
        private ApprovedDocumentView approvedDocumentView;

        [Inject]
        public IApprovalViewService ApprovalViewService { get; set; }

        [Parameter, EditorRequired]
        public string DocumentName { get; set; }

        [Parameter, EditorRequired]
        public byte[] Content { get; set; }

        protected override void OnInitialized()
        {
            this.approvalView = new ApprovalView
            {
                DocumentName = DocumentName,
                Content = Content,
                ApproverId = "ngozi@acme.example",
                ApproverName = "Ngozi Eze",
                ApproverTitle = "Managing Director"
            };
        }

        private async Task ApproveAsync() =>
            await RunAsync(async () =>
            {
                this.approvalView.SignatureImage = await this.signatureCanvas.ReadImageAsync();

                this.approvedDocumentView =
                    await ApprovalViewService.ApproveDocumentAsync(this.approvalView);
            });

        private async Task WriteNameAsync() =>
            await this.signatureCanvas.WriteTextAsync(this.approvalView.ApproverName ?? string.Empty);

        private async Task ClearAsync() =>
            await this.signatureCanvas.ClearAsync();

        // The click is the middle of the box, which is kept inside the page. A resized box keeps its size.
        private void PlaceSignature(PagePoint pagePoint)
        {
            bool isPlaced = this.approvalView.PageNumber > 0;
            double width = isPlaced ? this.approvalView.Width : SignatureWidth;
            double height = isPlaced ? this.approvalView.Height : SignatureHeight;
            this.approvalView.PageNumber = pagePoint.PageNumber;
            this.approvalView.Left = Math.Clamp(pagePoint.Left - width / 2, 0, 1 - width);
            this.approvalView.Top = Math.Clamp(pagePoint.Top - height / 2, 0, 1 - height);
            this.approvalView.Width = width;
            this.approvalView.Height = height;
        }

        private void ChangeSignature(PageMark pageMark)
        {
            this.approvalView.Left = pageMark.Left;
            this.approvalView.Top = pageMark.Top;
            this.approvalView.Width = pageMark.Width;
            this.approvalView.Height = pageMark.Height;
        }

        private List<PageMark> CreateMarks()
        {
            return
            [
                new PageMark
                {
                    PageNumber = this.approvalView.PageNumber,
                    Left = this.approvalView.Left,
                    Top = this.approvalView.Top,
                    Width = this.approvalView.Width,
                    Height = this.approvalView.Height,
                    Label = this.approvalView.ApproverName
                }
            ];
        }
    }
}
