// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Controls;
using Signaryx.Avalonia.Compositions;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Views.Components;

namespace Signaryx.Avalonia.Views.Pages
{
    /// <summary>
    /// The screen on which one person reads a document, and signs or declines it. Give it a Configuration to start.
    /// </summary>
    public class SigningPage : UserControl
    {
        public static readonly StyledProperty<SigningConfiguration> ConfigurationProperty =
            AvaloniaProperty.Register<SigningPage, SigningConfiguration>(nameof(Configuration));

        /// <summary>Raised when the signing was loaded, and each time its state changes.</summary>
        public event EventHandler<SigningView> SigningChanged;

        /// <summary>Which signer to show, and where the API is. Null shows nothing.</summary>
        public SigningConfiguration Configuration
        {
            get => GetValue(ConfigurationProperty);
            set => SetValue(ConfigurationProperty, value);
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == ConfigurationProperty)
            {
                Content = Configuration is null ? null : CreateSigningComponent(Configuration);
            }
        }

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
