// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;

namespace Signaryx.Avalonia.Views.Bases
{
    // Shows a web page inside the app, on devices that have a web view. Others have to use the browser.
    internal class WebPageBase : Decorator
    {
        private NativeWebView webView;
        private Uri address;

        /// <summary>Raised when this device turns out to have a web view, or to have none.</summary>
        public event EventHandler AvailabilityChanged;

        /// <summary>Whether this device turned out to have no web view.</summary>
        public bool IsUnavailable { get; private set; }

        public Uri Address
        {
            get => this.address;

            set
            {
                if (this.address == value)
                {
                    return;
                }

                this.address = value;
                RemoveWebView();

                if (value is not null)
                {
                    AddWebView(value);
                }
            }
        }

        private void AddWebView(Uri pageAddress)
        {
            this.webView = new NativeWebView();
            this.webView.PropertyChanged += OnWebViewPropertyChanged;
            this.webView.NavigationStarted += OnNavigationStarted;
            this.webView.Source = pageAddress;
            Child = this.webView;
        }

        private void RemoveWebView()
        {
            if (this.webView is null)
            {
                return;
            }

            this.webView.PropertyChanged -= OnWebViewPropertyChanged;
            this.webView.NavigationStarted -= OnNavigationStarted;
            this.webView = null;
            Child = null;
        }

        private void OnWebViewPropertyChanged(object sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == NativeWebView.AdapterInfoProperty)
            {
                IsUnavailable = this.webView.AdapterInfo
                    is null
                    or DetailedWebViewAdapterInfo { IsSupported: false }
                    or DetailedWebViewAdapterInfo { IsInstalled: false }
                    or DetailedWebViewAdapterInfo { UnavailableReason.Length: > 0 };

                AvailabilityChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        // A page can't lead to a file or a script of this device.
        private static void OnNavigationStarted(object sender, WebViewNavigationStartingEventArgs e)
        {
            if (e.Request is { IsAbsoluteUri: true } request
                && request.Scheme != Uri.UriSchemeHttps
                && request.Scheme != Uri.UriSchemeHttp
                && request.Scheme != "about"
                && request.Scheme != "blob")
            {
                e.Cancel = true;
            }
        }
    }
}
