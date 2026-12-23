// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Avalonia.Models.Services.Foundations.DocumentPages
{
    /// <summary>One page of a document, as a PNG image.</summary>
    internal class DocumentPage
    {
        public int Number { get; set; }
        public byte[] Image { get; set; }
    }
}
