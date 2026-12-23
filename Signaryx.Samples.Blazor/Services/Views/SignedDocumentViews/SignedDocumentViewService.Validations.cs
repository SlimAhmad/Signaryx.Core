// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews.Exceptions;

namespace Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewService
    {
        private static void ValidateAgreementView(AgreementView agreementView)
        {
            if (agreementView is null)
            {
                throw new InvalidSignedDocumentViewException(message: "Agreement is null.");
            }

            if (agreementView.Status != SigningSessionStatus.Completed)
            {
                throw new InvalidSignedDocumentViewException(message: "Not everyone signed yet.");
            }
        }
    }
}
