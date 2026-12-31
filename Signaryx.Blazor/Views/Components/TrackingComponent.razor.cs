// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Blazor.Models.Views.TrackingViews;
using Signaryx.Blazor.Services.Views.TrackingViews;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Views.Components
{
    /// <summary>Shows who signed and what happened, sends reminders, and cancels.</summary>
    public partial class TrackingComponent : ViewComponentBase
    {
        private (Guid TenantId, Guid SigningSessionId)? shownKey;
        private TrackingView trackingView;
        private string reminderResult;

        [Inject]
        internal ITrackingViewService TrackingViewService { get; set; }

        [Parameter, EditorRequired]
        public Guid TenantId { get; set; }

        [Parameter, EditorRequired]
        public Guid SigningSessionId { get; set; }

        /// <summary>The person in your application who follows the document. It goes in the audit trail.</summary>
        [Parameter, EditorRequired]
        public string ActorId { get; set; }

        /// <summary>Raised each time the status is read, so also when the component first shows.</summary>
        [Parameter]
        public EventCallback<SigningSessionStatus> OnStatusRead { get; set; }

        [Parameter]
        public EventCallback OnReminded { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            if (this.shownKey != (TenantId, SigningSessionId))
            {
                this.shownKey = (TenantId, SigningSessionId);
                this.trackingView = null;
                this.reminderResult = null;
                await RefreshAsync();
            }
        }

        private async Task RefreshAsync() =>
            await RunAsync(async () =>
                await ShowAsync(await TrackingViewService.RetrieveTrackingViewAsync(CreateSigningAction())));

        private async Task CancelAsync() =>
            await RunAsync(async () =>
                await ShowAsync(await TrackingViewService.CancelAgreementAsync(CreateSigningAction())));

        private async Task RemindAsync() =>
            await RunAsync(async () =>
            {
                List<string> names = await TrackingViewService.RemindSignersAsync(CreateSigningAction());

                this.reminderResult = names.Count > 0
                    ? $"Reminded {string.Join(" and ", names)}."
                    : "Nobody is due a reminder yet. The first goes out 23 hours after a person's turn begins.";

                await OnReminded.InvokeAsync();
            });

        private async ValueTask ShowAsync(TrackingView trackingView)
        {
            this.trackingView = trackingView;
            await OnStatusRead.InvokeAsync(trackingView.Status);
        }

        private SigningAction CreateSigningAction()
        {
            return new SigningAction
            {
                TenantId = TenantId,
                SigningSessionId = SigningSessionId,
                ActorId = ActorId
            };
        }

        private static string FormatStatus(SigningSessionStatus status) =>
            status switch
            {
                SigningSessionStatus.Created => "Not sent yet",
                SigningSessionStatus.InProgress => "Out for signature",
                _ => status.ToString()
            };

        private static string FormatSignerStatus(SignerTrackingView signer)
        {
            return signer.Status switch
            {
                SignerTrackingStatus.Signed => $"Signed {FormatDate(signer.AnsweredDate)}",
                SignerTrackingStatus.Declined => $"Declined {FormatDate(signer.AnsweredDate)}",
                SignerTrackingStatus.Turn => "Their turn to sign",
                SignerTrackingStatus.Waiting => "Waiting for others",
                _ => "Did not sign"
            };
        }

        private static string FormatDate(DateTimeOffset? date) =>
            $"{date:d MMM HH:mm} UTC";
    }
}
