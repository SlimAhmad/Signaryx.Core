// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Maui.Controls;

namespace Signaryx.Maui.Views.Bases
{
    // Looks like the Button of the app's own theme, which MAUI only applies to Button itself.
    internal class ButtonBase : Button
    {
        public ButtonBase() =>
            SetDynamicResource(StyleProperty, typeof(Button).FullName);
    }
}
