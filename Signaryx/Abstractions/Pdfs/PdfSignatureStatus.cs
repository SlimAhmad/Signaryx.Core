// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Abstractions.Pdfs
{
    public enum PdfSignatureStatus
    {
        /// <summary>
        /// Nothing proves the signature wrong, but it can't be confirmed either. For example, the
        /// certificate isn't trusted here, or it could not be checked for revocation.
        /// </summary>
        Unconfirmed,

        /// <summary>The PDF is unchanged since it was signed, and the certificate is trusted.</summary>
        Valid,

        /// <summary>The PDF was changed after it was signed, or the signature is wrong.</summary>
        Invalid
    }
}
