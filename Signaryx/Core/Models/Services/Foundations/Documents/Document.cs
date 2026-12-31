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

        /// <summary>
        /// The signing session that this version is the signed document of. Only Signaryx sets it, so a document
        /// that an application adds can never pass for a signed one.
        /// </summary>
        public Guid? SigningSessionId { get; internal set; }

        public DateTimeOffset CreatedDate { get; set; }
    }
}
