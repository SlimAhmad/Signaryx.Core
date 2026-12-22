// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.Documents
{
    public class Document
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid OriginalDocumentId { get; set; }
        public int Version { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }
        public string FileReference { get; set; }
        public string Hash { get; set; }
        public long Size { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
