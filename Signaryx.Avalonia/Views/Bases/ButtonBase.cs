// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia.Controls;

namespace Signaryx.Avalonia.Views.Bases
{
    // Looks like the Button of the app's own theme.
    internal class ButtonBase : Button
    {
        protected override Type StyleKeyOverride => typeof(Button);
    }
}
