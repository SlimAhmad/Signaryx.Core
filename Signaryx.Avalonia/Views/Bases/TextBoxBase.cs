// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia.Controls;

namespace Signaryx.Avalonia.Views.Bases
{
    // Looks like the TextBox of the app's own theme.
    internal class TextBoxBase : TextBox
    {
        protected override Type StyleKeyOverride => typeof(TextBox);
    }
}
