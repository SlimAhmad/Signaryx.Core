// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Blazor.Models.Views.ApprovalViews
{
    public class ApprovalView
    {
        public Guid TenantId { get; set; }
        public Guid DocumentId { get; set; }
        public Guid SignatureIdentityId { get; set; }
        public string ApproverId { get; set; }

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
