// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Signaryx.Avalonia.Models.Views.SigningViews;

namespace Signaryx.Avalonia.Views.Bases
{
    // Shows on the page where the signature goes. The page is always white, whatever the theme is.
    internal class SignHereMark : Panel
    {
        private static readonly Color InkColor = Color.Parse("#1D4ED8");

        public SignHereMark(SigningFieldView field)
        {
            Field = field;
            IsHitTestVisible = false;

            Children.Add(new Rectangle
            {
                Fill = new SolidColorBrush(InkColor, opacity: 0.12),
                RadiusX = 3,
                RadiusY = 3,
                Stroke = new SolidColorBrush(InkColor),
                StrokeDashArray = [4, 3],
                StrokeThickness = 1.5
            });

            Children.Add(new TextBlock
            {
                FontSize = 11,
                Foreground = new SolidColorBrush(InkColor),
                HorizontalAlignment = HorizontalAlignment.Center,
                Text = "Sign here",
                VerticalAlignment = VerticalAlignment.Center
            });
        }

        public SigningFieldView Field { get; }
    }
}
