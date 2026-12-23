// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews;

namespace Signaryx.Samples.Blazor.Services.Views.TrackingViews
{
    public interface ITrackingViewService
    {
        /// <summary>Asks the signing vendor for news first, if one handles the agreement.</summary>
        ValueTask<TrackingView> RetrieveTrackingViewAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default);

        /// <summary>Returns the names of the people it reminded.</summary>
        ValueTask<List<string>> RemindSignersAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default);

        ValueTask<TrackingView> CancelAgreementAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default);
    }
}
