// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;
using Signaryx.Maui.Models.Views.SigningViews;

namespace Signaryx.Maui.Services.Orchestrations.SigningViews
{
    internal interface ISigningViewOrchestrationService
    {
        ValueTask<SigningView> RetrieveSigningViewAsync(CancellationToken cancellationToken = default);

        ValueTask<List<DocumentPage>> RetrieveDocumentPagesAsync(CancellationToken cancellationToken = default);

        ValueTask<Uri> RetrieveSigningPageAsync(CancellationToken cancellationToken = default);

        ValueTask<DateTimeOffset> AddSigningCodeAsync(CancellationToken cancellationToken = default);

        ValueTask<SigningView> ConfirmSigningCodeAsync(
            string code,
            CancellationToken cancellationToken = default);

        ValueTask<SigningView> SignDocumentAsync(
            byte[] image,
            CancellationToken cancellationToken = default);

        ValueTask<SigningView> DeclineDocumentAsync(
            string reason,
            CancellationToken cancellationToken = default);
    }
}
