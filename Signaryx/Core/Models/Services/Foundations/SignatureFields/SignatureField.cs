// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.SignatureFields
{
    public class SignatureField
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid ParticipantId { get; set; }

        /// <summary>The page the signature goes on. The first page is 1.</summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// The position and size are fractions of the page as a reader sees it, from 0 to 1, measured
        /// from its top left corner.
        /// </summary>
        public double Left { get; set; }

        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        /// <summary>The participant's signature. Signaryx fills it in when they sign.</summary>
        public byte[] Image { get; set; }

        public DateTimeOffset? SignedDate { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
