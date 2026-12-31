// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Blazor.Models.Views.ApprovalViews
{
    /// <summary>The document before or after its approval.</summary>
    public class ApprovalDocumentView
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Version { get; set; }
        public string Hash { get; set; }
        public byte[] Content { get; set; }
    }
}
