// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia.Controls;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Services.Orchestrations.SigningViews;

namespace Signaryx.Avalonia.Views.Components
{
    internal partial class SigningComponent : UserControl
    {
        public SigningComponent(ISigningViewOrchestrationService signingViewOrchestrationService) =>
            InitializeComponent();

        public event EventHandler<SigningView> SigningChanged { add { } remove { } }
    }
}
