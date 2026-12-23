// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;

namespace Signaryx.Maui.Views.Bases
{
    internal class DocumentPageBase : Border
    {
        private readonly Image image = new() { Aspect = Aspect.AspectFit };

        public DocumentPageBase()
        {
            BackgroundColor = Colors.White;
            Margin = new Thickness(left: 0, top: 0, right: 0, bottom: 12);
            Stroke = Colors.Silver;
            StrokeThickness = 1;
            Content = this.image;
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is DocumentPage page)
            {
                this.image.Source = ImageSource.FromStream(() => new MemoryStream(page.Image));
                SemanticProperties.SetDescription(this.image, $"Page {page.Number}");
            }
        }
    }
}
