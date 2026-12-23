// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Samples.Blazor.Models.Views.ApprovalViews
{
    public class ApprovalView
    {
        public string DocumentName { get; set; }
        public byte[] Content { get; set; }
        public string ApproverId { get; set; }
        public string ApproverName { get; set; }
        public string ApproverTitle { get; set; }
        public byte[] SignatureImage { get; set; }
        public int PageNumber { get; set; }
        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
