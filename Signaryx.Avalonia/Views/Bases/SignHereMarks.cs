// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Signaryx.Avalonia.Models.Views.SigningViews;

namespace Signaryx.Avalonia.Views.Bases
{
    // Lies over a page and puts each mark on its fraction of that page.
    internal class SignHereMarks : Panel
    {
        public void Show(IEnumerable<SigningFieldView> fields)
        {
            Children.Clear();
            Children.AddRange(fields.Select(field => new SignHereMark(field)));
        }

        // The page decides how much space there is, so the marks never ask for any.
        protected override Size MeasureOverride(Size availableSize)
        {
            foreach (Control child in Children)
            {
                child.Measure(availableSize);
            }

            return default;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            foreach (SignHereMark mark in Children.OfType<SignHereMark>())
            {
                mark.Arrange(new Rect(
                    mark.Field.Left * finalSize.Width,
                    mark.Field.Top * finalSize.Height,
                    mark.Field.Width * finalSize.Width,
                    mark.Field.Height * finalSize.Height));
            }

            return finalSize;
        }
    }
}
