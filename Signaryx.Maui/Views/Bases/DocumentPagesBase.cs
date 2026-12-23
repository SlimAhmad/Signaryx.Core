// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;
using Signaryx.Maui.Models.Views.SigningViews;

namespace Signaryx.Maui.Views.Bases
{
    // Only the pages near the screen are decoded, so a long document doesn't fill the memory of a phone.
    internal class DocumentPagesBase : CollectionView
    {
        private IReadOnlyList<DocumentPage> pages = [];
        private IReadOnlyList<SigningFieldView> fields = [];

        public DocumentPagesBase() =>
            ItemTemplate = new DataTemplate(() => new DocumentPageBase(this));

        /// <summary>Raised when the places to mark on the pages change.</summary>
        public event EventHandler FieldsChanged;

        public IReadOnlyList<SigningFieldView> Fields
        {
            get => this.fields;

            set
            {
                if (this.fields != value)
                {
                    this.fields = value;
                    FieldsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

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
