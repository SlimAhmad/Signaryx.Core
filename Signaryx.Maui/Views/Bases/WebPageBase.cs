// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;

namespace Signaryx.Maui.Views.Bases
{
    // Shows a web page inside the app.
    internal class WebPageBase : ContentView
    {
        private Uri address;

        public Uri Address
        {
            get => this.address;

            set
            {
                if (this.address != value)
                {
                    this.address = value;
                    Content = value is null ? null : CreateWebView(value);
                }
            }
        }

        private static WebView CreateWebView(Uri pageAddress)
        {
            var webView = new WebView();
            webView.Navigating += OnNavigating;
            webView.Source = new UrlWebViewSource { Url = pageAddress.AbsoluteUri };

            return webView;
        }

        // A page can't lead to a file, a script or another app of this device.
        private static void OnNavigating(object sender, WebNavigatingEventArgs e)
        {
            if (Uri.TryCreate(e.Url, UriKind.Absolute, out Uri target)
                && target.Scheme != Uri.UriSchemeHttps
                && target.Scheme != Uri.UriSchemeHttp
                && target.Scheme != "about"
                && target.Scheme != "blob")
            {
                e.Cancel = true;
            }
        }
    }
}
