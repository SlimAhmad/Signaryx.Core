// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Views.SigningViews;

namespace Signaryx.Avalonia.Services.Orchestrations.SigningViews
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
