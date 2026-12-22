// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Signaryx.Pdf.Models.Checks
{
    /// <summary>How the engine checks the digital signatures in a PDF.</summary>
    public class PdfCheckOptions
    {
        /// <summary>
        /// Root certificates to trust as well as those of the operating system, such as a company's own.
        /// </summary>
        public IReadOnlyList<X509Certificate2> TrustedRoots { get; set; } = [];

        /// <summary>
        /// Whether to ask the issuer if a certificate was revoked. Needs network access. On by default.
        /// </summary>
        public bool ChecksRevocation { get; set; } = true;

        /// <summary>
        /// Addresses inside a private network that the engine may reach, such as a company's own list of
        /// revoked certificates. Any other private address that a certificate names is refused, because a
        /// PDF from a stranger could use it to reach the network behind the app.
        /// </summary>
        public IReadOnlyList<Uri> PrivateAddresses { get; set; } = [];
    }
}
