// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Maui.Controls;

namespace Signaryx.Maui.Views.Bases
{
    // Looks like the Entry of the app's own theme, which MAUI only applies to Entry itself.
    internal class TextBoxBase : Entry
    {
        public TextBoxBase() =>
            SetDynamicResource(StyleProperty, typeof(Entry).FullName);
    }
}
