// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;
using Signaryx.Maui.Models.Views.SigningViews;

namespace Signaryx.Maui.Views.Bases
{
    internal class DocumentPageBase : Border
    {
        private readonly DocumentPagesBase documentPages;
        private readonly Image image = new() { Aspect = Aspect.AspectFit };
        private readonly AbsoluteLayout marks = new() { InputTransparent = true };

        public DocumentPageBase(DocumentPagesBase documentPages)
        {
            this.documentPages = documentPages;
            BackgroundColor = Colors.White;
            Margin = new Thickness(left: 0, top: 0, right: 0, bottom: 12);
            Stroke = Colors.Silver;
            StrokeThickness = 1;
            Content = new Grid { this.image, this.marks };
            this.documentPages.FieldsChanged += (_, _) => ShowMarks();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is DocumentPage page)
            {
                this.image.Source = ImageSource.FromStream(() => new MemoryStream(page.Image));
                ShowMarks();
            }
        }

        private void ShowMarks()
        {
            if (BindingContext is DocumentPage page)
            {
                this.marks.Clear();

                foreach (SigningFieldView field in this.documentPages.Fields
                    .Where(field => field.PageNumber == page.Number))
                {
                    this.marks.Add(new SignHereMark(field));
                }

                SemanticProperties.SetDescription(
                    this.image,
                    this.marks.Count > 0
                        ? $"Page {page.Number}. Your signature goes on this page."
                        : $"Page {page.Number}");
            }
        }
    }
}
