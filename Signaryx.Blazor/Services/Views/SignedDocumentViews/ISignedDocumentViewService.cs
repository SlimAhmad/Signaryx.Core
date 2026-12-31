// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.SignedDocumentViews;

namespace Signaryx.Blazor.Services.Views.SignedDocumentViews
{
    internal interface ISignedDocumentViewService
    {
        /// <summary>Repeating the request returns the same document.</summary>
        ValueTask<SignedDocumentView> CreateSignedDocumentViewAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
