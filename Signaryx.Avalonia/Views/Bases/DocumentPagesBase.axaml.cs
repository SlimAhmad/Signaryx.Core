// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Views.SigningViews;

namespace Signaryx.Avalonia.Views.Bases
{
    internal partial class DocumentPagesBase : UserControl
    {
        private IReadOnlyList<DocumentPage> pages = [];
        private IReadOnlyList<SigningFieldView> fields = [];

        public DocumentPagesBase()
        {
            InitializeComponent();
            PageList.ItemTemplate = new FuncDataTemplate<DocumentPage>((page, _) =>
                page is null ? null : new DocumentPageBase(this, page));
        }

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
                PageList.ItemsSource = this.pages;
            }
        }
    }
}
