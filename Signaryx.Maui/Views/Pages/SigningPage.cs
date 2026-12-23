// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Compositions;
using Signaryx.Maui.Models.Configurations;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Views.Components;

namespace Signaryx.Maui.Views.Pages
{
    /// <summary>
    /// The page on which one person reads a document, and signs or declines it. Give it a Configuration to start.
    /// </summary>
    public class SigningPage : ContentPage
    {
        public static readonly BindableProperty ConfigurationProperty =
            BindableProperty.Create(
                nameof(Configuration),
                typeof(SigningConfiguration),
                typeof(SigningPage),
                propertyChanged: (signingPage, _, _) => ((SigningPage)signingPage).ShowSigning());

        /// <summary>Raised when the signing was loaded, and each time its state changes.</summary>
        public event EventHandler<SigningView> SigningChanged;

        /// <summary>Which signer to show, and where the API is. Null shows nothing.</summary>
        public SigningConfiguration Configuration
        {
            get => (SigningConfiguration)GetValue(ConfigurationProperty);
            set => SetValue(ConfigurationProperty, value);
        }

        private void ShowSigning() =>
            Content = Configuration is null ? null : CreateSigningComponent(Configuration);

        private SigningComponent CreateSigningComponent(SigningConfiguration signingConfiguration)
        {
            var signingComponent = new SigningComponent(
                SigningComposition.Compose(signingConfiguration),
                signingConfiguration.UsesBrowser);

            signingComponent.SigningChanged += (_, signingView) => SigningChanged?.Invoke(this, signingView);

            return signingComponent;
        }
    }
}
