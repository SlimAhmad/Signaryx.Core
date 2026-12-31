// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.SigningViews;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.SigningViews
{
    internal interface ISigningViewService
    {
        ValueTask<SigningView> RetrieveSigningViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Asks the signing vendor for news first, if one collects the signatures.</summary>
        ValueTask<SigningView> RefreshSigningViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Returns the PDF. Once everyone has signed, it is the signed PDF.</summary>
        ValueTask<byte[]> RetrieveDocumentContentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Finds the signing vendor's page for this person. Whoever has its address can sign.</summary>
        ValueTask<Uri> RetrieveSigningPageAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Returns when the code expires.</summary>
        ValueTask<DateTimeOffset> SendCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningView> ConfirmCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default);

        ValueTask<SigningView> SignAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default);

        ValueTask<SigningView> DeclineAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);
    }
}
