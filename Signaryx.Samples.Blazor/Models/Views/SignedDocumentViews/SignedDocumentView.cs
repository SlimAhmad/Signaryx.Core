// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews
{
    public class SignedDocumentView
    {
        public string Name { get; set; }
        public int Version { get; set; }
        public string Hash { get; set; }
        public byte[] Content { get; set; }
        public List<PdfSignature> Signatures { get; set; } = [];
    }
}
