// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Services.Orchestrations.SigningViews;

namespace Signaryx.Maui.Views.Components
{
    internal partial class SigningComponent : ContentView
    {
        public SigningComponent(
            ISigningViewOrchestrationService signingViewOrchestrationService,
            bool usesBrowser = false)
        {
            InitializeComponent();
            SigningChanged?.Invoke(this, e: null);
        }

        /// <summary>Raised when the signing was loaded, or when the person or the API changed it.</summary>
        public event EventHandler<SigningView> SigningChanged;
    }
}
