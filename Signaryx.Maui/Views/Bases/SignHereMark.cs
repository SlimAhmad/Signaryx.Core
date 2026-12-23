// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using Signaryx.Maui.Models.Views.SigningViews;

namespace Signaryx.Maui.Views.Bases
{
    // Shows on the page where the signature goes. The page is always white, whatever the theme is.
    internal class SignHereMark : Border
    {
        private static readonly Color InkColor = Color.FromArgb("#1D4ED8");

        public SignHereMark(SigningFieldView field)
        {
            BackgroundColor = InkColor.WithAlpha(0.12f);
            InputTransparent = true;
            Stroke = InkColor;
            StrokeDashArray = [4, 3];
            StrokeShape = new RoundRectangle { CornerRadius = 3 };
            StrokeThickness = 1.5;

            Content = new Label
            {
                FontSize = 11,
                HorizontalOptions = LayoutOptions.Center,
                LineBreakMode = LineBreakMode.NoWrap,
                Text = "Sign here",
                TextColor = InkColor,
                VerticalOptions = LayoutOptions.Center
            };

            AbsoluteLayout.SetLayoutFlags(this, AbsoluteLayoutFlags.All);

            AbsoluteLayout.SetLayoutBounds(this, new Rect(
                FindPosition(field.Left, field.Width),
                FindPosition(field.Top, field.Height),
                field.Width,
                field.Height));
        }

        // AbsoluteLayout takes a position as a fraction of the space that the mark leaves free.
        private static double FindPosition(double start, double size) =>
            size >= 1 ? 0 : Math.Clamp(start / (1 - size), min: 0, max: 1);
    }
}
