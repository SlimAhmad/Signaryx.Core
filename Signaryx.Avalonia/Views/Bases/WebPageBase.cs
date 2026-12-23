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

        /// <summary>Raised when this device turns out to have a web view, or not to have one.</summary>
        public event EventHandler AvailabilityChanged;

        public bool IsAvailable { get; private set; }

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
            SetAvailability(isAvailable: false);
        }

        private void OnWebViewPropertyChanged(object sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == NativeWebView.AdapterInfoProperty)
            {
                SetAvailability(
                    this.webView.AdapterInfo is not null
                    and not DetailedWebViewAdapterInfo { IsSupported: false }
                    and not DetailedWebViewAdapterInfo { IsInstalled: false });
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

        private void SetAvailability(bool isAvailable)
        {
            if (IsAvailable == isAvailable && Child is not null && isAvailable)
            {
                return;
            }

            IsAvailable = isAvailable;
            AvailabilityChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
