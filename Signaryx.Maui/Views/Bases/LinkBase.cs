// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;

namespace Signaryx.Maui.Views.Bases
{
    // A button that opens a page in the browser of this device.
    internal class LinkBase : ButtonBase
    {
        public Uri NavigateUri { get; set; }
        public IBrowser Browser { get; set; } = Microsoft.Maui.ApplicationModel.Browser.Default;

        /// <summary>Opens the page, and returns whether this device could do that.</summary>
        public async ValueTask<bool> OpenAsync() =>
            await Browser.OpenAsync(NavigateUri, BrowserLaunchMode.External);
    }
}
