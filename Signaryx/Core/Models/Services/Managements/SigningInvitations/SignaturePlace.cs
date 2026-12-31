// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Managements.SigningInvitations
{
    /// <summary>
    /// A place for a signature. The position and size are fractions of the page as a reader sees it, from 0 to 1,
    /// measured from its top left corner.
    /// </summary>
    public class SignaturePlace
    {
        /// <summary>The id that the signature field gets.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>The page the signature goes on. The first page is 1.</summary>
        public int PageNumber { get; set; } = 1;

        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; } = 0.3;
        public double Height { get; set; } = 0.08;
    }
}
