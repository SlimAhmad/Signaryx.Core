// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;

namespace Signaryx.Blazor.Services.Views.SavedSignatureViews
{
    internal interface ISavedSignatureViewService
    {
        /// <summary>Returns the same signature with its Id.</summary>
        ValueTask<SavedSignatureView> AddSavedSignatureViewAsync(
            SavedSignatureView savedSignatureView,
            CancellationToken cancellationToken = default);
    }
}
