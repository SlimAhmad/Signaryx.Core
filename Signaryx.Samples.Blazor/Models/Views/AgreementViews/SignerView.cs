// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Blazor.Models.Views.AgreementViews
{
    public class SignerView
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int SigningOrder { get; set; }
        public bool RequiresCode { get; set; }

        /// <summary>
        /// The place for the signature, or 0 when it is not placed yet. Position and size are fractions of the page.
        /// </summary>
        public int PageNumber { get; set; }

        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
