// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions;

namespace Signaryx.Samples.Blazor.Services.Views.TrackingViews
{
    public partial class TrackingViewService
    {
        private static void ValidateAgreementView(AgreementView agreementView)
        {
            if (agreementView is null)
            {
                throw new InvalidTrackingViewException(message: "Agreement is null.");
            }
        }
    }
}
