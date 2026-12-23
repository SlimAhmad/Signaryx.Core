// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;

namespace Signaryx.Avalonia.Views.Bases
{
    internal partial class DocumentPagesBase : UserControl
    {
        private IReadOnlyList<DocumentPage> pages = [];

        public DocumentPagesBase()
        {
            InitializeComponent();
            PageList.ItemTemplate = new FuncDataTemplate<DocumentPage>((page, _) => CreatePageControl(page));
        }

        public IReadOnlyList<DocumentPage> Pages
        {
            get => this.pages;

            set
            {
                this.pages = value ?? [];
                PageList.ItemsSource = this.pages;
            }
        }

        private Control CreatePageControl(DocumentPage page)
        {
            if (page is null)
            {
                return null;
            }

            using var stream = new MemoryStream(page.Image);
            var image = new Image { Source = new Bitmap(stream), Stretch = Stretch.Uniform };
            AutomationProperties.SetName(image, $"Page {page.Number} of {this.pages.Count}");

            return new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.Silver,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 12),
                Child = image
            };
        }
    }
}
