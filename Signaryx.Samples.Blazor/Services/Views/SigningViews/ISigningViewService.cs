// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;

namespace Signaryx.Samples.Blazor.Services.Views.SigningViews
{
    public interface ISigningViewService
    {
        /// <summary>Says whether everyone who signs before this person has signed.</summary>
        ValueTask<bool> IsTurnAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default);

        ValueTask<DateTimeOffset> SendCodeAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default);

        ValueTask<bool> ConfirmCodeAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSessionStatus> SignAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSessionStatus> DeclineAsync(
            SigningView signingView,
            CancellationToken cancellationToken = default);
    }
}
