// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Signaryx.Maui.Views.Bases
{
    // Looks like the Button of the app's own theme, which MAUI only applies to Button itself.
    internal class ButtonBase : Button
    {
        public ButtonBase() =>
            SetDynamicResource(StyleProperty, typeof(Button).FullName);

        protected override void OnHandlerChanging(HandlerChangingEventArgs args)
        {
            base.OnHandlerChanging(args);
            UseReadableText();
        }

        // Android writes dark text on a button in the dark theme, also when the app gave its buttons a dark
        // colour. An app that styles its buttons chooses the colour of the text itself.
        private void UseReadableText()
        {
            if (IsSet(TextColorProperty) is false)
            {
                this.SetAppThemeColor(TextColorProperty, light: null, dark: Colors.White);
            }
        }
    }
}
