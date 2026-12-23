// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;

namespace Signaryx.Samples.Blazor.Services.Views.AgreementViews
{
    public interface IAgreementViewService
    {
        ValueTask<AgreementView> SendAgreementViewAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default);
    }
}
