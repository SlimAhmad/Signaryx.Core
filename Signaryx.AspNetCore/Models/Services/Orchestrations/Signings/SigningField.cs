// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.AspNetCore.Models.Services.Orchestrations.Signings
{
    /// <summary>
    /// A place where this person's signature goes. The position and size are fractions of the page as a reader
    /// sees it, from 0 to 1, measured from its top left corner.
    /// </summary>
    public class SigningField
    {
        /// <summary>The first page is 1.</summary>
        public int PageNumber { get; set; }

        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
