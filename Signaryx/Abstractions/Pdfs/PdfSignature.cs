// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Abstractions.Pdfs
{
    /// <summary>What a check found out about one digital signature in a PDF.</summary>
    public class PdfSignature
    {
        /// <summary>The name of the signature's field in the PDF.</summary>
        public string FieldName { get; set; }

        /// <summary>The name in the certificate that signed. Trust it only when the status is valid.</summary>
        public string SignerName { get; set; }

        public PdfSignatureStatus Status { get; set; }

        /// <summary>Why the signature is not valid, or null when it is.</summary>
        public string StatusReason { get; set; }

        /// <summary>
        /// When the PDF was signed, or null when it isn't known. Without a trusted timestamp this is only
        /// what the signer's computer said.
        /// </summary>
        public DateTimeOffset? SignedDate { get; set; }

        /// <summary>Whether a trusted timestamp server confirmed the signed date.</summary>
        public bool HasTrustedTimestamp { get; set; }

        /// <summary>
        /// When the evidence for a valid signature runs out, because a certificate that it rests on expires.
        /// Renew the seal before then. Null when the signature is not valid.
        /// </summary>
        public DateTimeOffset? RenewBeforeDate { get; set; }
    }
}
