// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews;

namespace Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews
{
    public interface ISignedDocumentViewService
    {
        /// <summary>Repeating the request returns the same document.</summary>
        ValueTask<SignedDocumentView> CreateSignedDocumentViewAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default);
    }
}
