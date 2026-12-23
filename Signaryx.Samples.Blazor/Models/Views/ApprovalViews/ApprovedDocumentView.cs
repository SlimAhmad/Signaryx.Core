// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Samples.Blazor.Models.Views.ApprovalViews
{
    public class ApprovedDocumentView
    {
        public string Name { get; set; }
        public int Version { get; set; }
        public string Hash { get; set; }
        public byte[] Content { get; set; }
    }
}
