// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.TrackingViews;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.TrackingViews
{
    internal interface ITrackingViewService
    {
        /// <summary>Asks the signing vendor for news first, if one collects the signatures.</summary>
        ValueTask<TrackingView> RetrieveTrackingViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Returns the names of the people it reminded.</summary>
        ValueTask<List<string>> RemindSignersAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<TrackingView> CancelAgreementAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);
    }
}
