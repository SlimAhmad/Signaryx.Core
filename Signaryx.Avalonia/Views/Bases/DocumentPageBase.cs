// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;

namespace Signaryx.Avalonia.Views.Bases
{
    internal class DocumentPageBase : Border
    {
        private readonly DocumentPagesBase documentPages;
        private readonly DocumentPage page;
        private readonly Image image;
        private readonly SignHereMarks marks = new();

        public DocumentPageBase(DocumentPagesBase documentPages, DocumentPage page)
        {
            this.documentPages = documentPages;
            this.page = page;
            using var stream = new MemoryStream(page.Image);
            this.image = new Image { Source = new Bitmap(stream), Stretch = Stretch.Uniform };
            Background = Brushes.White;
            BorderBrush = Brushes.Silver;
            BorderThickness = new Thickness(1);
            Margin = new Thickness(0, 0, 0, 12);
            Child = new Panel { Children = { this.image, this.marks } };
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            this.documentPages.FieldsChanged += OnFieldsChanged;
            ShowMarks();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            this.documentPages.FieldsChanged -= OnFieldsChanged;
        }

        private void OnFieldsChanged(object sender, EventArgs e) =>
            ShowMarks();

        private void ShowMarks()
        {
            this.marks.Show(this.documentPages.Fields.Where(field => field.PageNumber == this.page.Number));
            string name = $"Page {this.page.Number} of {this.documentPages.Pages.Count}";

            AutomationProperties.SetName(
                this.image,
                this.marks.Children.Count > 0 ? $"{name}. Your signature goes on this page." : name);
        }
    }
}
