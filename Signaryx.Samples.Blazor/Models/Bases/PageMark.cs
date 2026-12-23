// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Samples.Blazor.Models.Bases
{
    /// <summary>A labelled box on a page. Position and size are fractions of the page.</summary>
    public class PageMark
    {
        /// <summary>The place of the mark in the list. It also picks the color.</summary>
        public int Index { get; set; }

        public int PageNumber { get; set; }
        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string Label { get; set; }
    }
}
