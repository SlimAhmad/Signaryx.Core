// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Blazor.Models.Bases;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Blazor.Services.Views.ApprovalViews;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>
    /// Lets one person approve a stored document with their saved signature. Confirm who the person is, and that
    /// they may approve, before you show it.
    /// </summary>
    public partial class ApprovalComponent : ViewComponentBase
    {
        private const double SignatureWidth = 0.3;
        private const double SignatureHeight = 0.06;
        private (Guid TenantId, Guid DocumentId)? shownKey;
        private ApprovalView approvalView;
        private ApprovalDocumentView documentView;
        private bool isShown;
        private bool isApproved;

        [Inject]
        internal IApprovalViewService ApprovalViewService { get; set; }

        [Parameter, EditorRequired]
        public Guid TenantId { get; set; }

        /// <summary>The newest version of a stored document.</summary>
        [Parameter, EditorRequired]
        public Guid DocumentId { get; set; }

        /// <summary>The approver's saved signature, such as one from SavedSignatureComponent.</summary>
        [Parameter, EditorRequired]
        public Guid SignatureIdentityId { get; set; }

        [Parameter, EditorRequired]
        public string ApproverId { get; set; }

        /// <summary>Raised with the approved version of the document.</summary>
        [Parameter]
        public EventCallback<ApprovalDocumentView> OnApproved { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            // The new version has another Id, and an application may pass it right back.
            bool isApprovedVersion = this.isApproved && this.documentView.Id == DocumentId;

            if (this.shownKey != (TenantId, DocumentId) && isApprovedVersion is false)
            {
                this.shownKey = (TenantId, DocumentId);
                this.approvalView = new ApprovalView();
                this.documentView = null;
                this.isShown = false;
                this.isApproved = false;

                await RunAsync(async () =>
                    this.documentView = await ApprovalViewService.RetrieveDocumentAsync(FillApprovalView()));
            }
        }

        private async Task ApproveAsync() =>
            await RunAsync(async () =>
            {
                this.documentView = await ApprovalViewService.ApproveDocumentAsync(FillApprovalView());
                this.isApproved = true;
                await OnApproved.InvokeAsync(this.documentView);
            });

        private ApprovalView FillApprovalView()
        {
            this.approvalView.TenantId = TenantId;
            this.approvalView.DocumentId = DocumentId;
            this.approvalView.SignatureIdentityId = SignatureIdentityId;
            this.approvalView.ApproverId = ApproverId;

            return this.approvalView;
        }

        // Nobody can approve a document that they couldn't read.
        private void ChangeShown(bool isShown) =>
            this.isShown = isShown;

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
                    Label = "Your signature"
                }
            ];
        }
    }
}
