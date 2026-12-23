// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;

namespace Signaryx.Maui.Views.Bases
{
    // Only the pages near the screen are decoded, so a long document doesn't fill the memory of a phone.
    internal class DocumentPagesBase : CollectionView
    {
        private IReadOnlyList<DocumentPage> pages = [];

        public DocumentPagesBase() =>
            ItemTemplate = new DataTemplate(typeof(DocumentPageBase));

        public IReadOnlyList<DocumentPage> Pages
        {
            get => this.pages;

            set
            {
                this.pages = value ?? [];
                ItemsSource = this.pages;
            }
        }
    }
}
