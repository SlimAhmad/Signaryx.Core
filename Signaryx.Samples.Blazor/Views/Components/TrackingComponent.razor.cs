// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews;
using Signaryx.Samples.Blazor.Services.Views.TrackingViews;

namespace Signaryx.Samples.Blazor.Views.Components
{
    public partial class TrackingComponent : ViewComponentBase
    {
        private TrackingView trackingView;
        private string reminderResult;

        [Inject]
        public ITrackingViewService TrackingViewService { get; set; }

        [Parameter, EditorRequired]
        public AgreementView Agreement { get; set; }

        [Parameter]
        public EventCallback<SigningSessionStatus> OnStatusChanged { get; set; }

        [Parameter]
        public EventCallback OnReminded { get; set; }

        protected override async Task OnInitializedAsync() =>
            await RefreshAsync();

        private async Task RefreshAsync() =>
            await RunAsync(async () =>
                await ShowAsync(await TrackingViewService.RetrieveTrackingViewAsync(Agreement)));

        private async Task CancelAsync() =>
            await RunAsync(async () =>
                await ShowAsync(await TrackingViewService.CancelAgreementAsync(Agreement)));

        private async Task RemindAsync() =>
            await RunAsync(async () =>
            {
                List<string> names = await TrackingViewService.RemindSignersAsync(Agreement);

                this.reminderResult = names.Count > 0
                    ? $"Reminded {string.Join(" and ", names)}."
                    : "Nobody is due a reminder yet. The first goes out 23 hours after a person's turn begins.";

                await OnReminded.InvokeAsync();
            });

        private async ValueTask ShowAsync(TrackingView trackingView)
        {
            this.trackingView = trackingView;
            await OnStatusChanged.InvokeAsync(trackingView.Status);
        }

        private static string FormatStatus(SigningSessionStatus status) =>
            status == SigningSessionStatus.InProgress ? "Out for signature" : status.ToString();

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
