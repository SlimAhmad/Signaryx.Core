// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Abstractions.Pdfs
{
    /// <summary>
    /// An image to draw on one page of a PDF. The position and size are fractions of the page as a
    /// reader sees it, from 0 to 1, measured from its top left corner. The same values therefore work
    /// for every page size and rotation. The image keeps its proportions and is centred in the area.
    /// </summary>
    public class PdfStamp
    {
        /// <summary>A PNG or JPEG image.</summary>
        public byte[] Image { get; set; }

        /// <summary>The page to draw on. The first page is 1.</summary>
        public int PageNumber { get; set; }

        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
