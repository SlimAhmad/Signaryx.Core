// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Signaryx.Abstractions.Pdfs
{
    /// <summary>How the engine seals finished PDFs. The certificate and key stay with the app.</summary>
    public class PdfSealOptions
    {
        /// <summary>
        /// The certificate to seal with. It must have its private key, unless <see cref="Key"/> is set.
        /// </summary>
        public X509Certificate2 Certificate { get; set; }

        /// <summary>The certificates that issued the certificate, up to its root.</summary>
        public IReadOnlyList<X509Certificate2> IssuerCertificates { get; set; } = [];

        /// <summary>Signs in place of the certificate's own private key. Optional.</summary>
        public IPdfSealKey Key { get; set; }

        public PdfSealLevel Level { get; set; }

        /// <summary>The address of an RFC 3161 timestamp server. Not used by a basic seal.</summary>
        public Uri TimestampServer { get; set; }

        /// <summary>
        /// The certificates that issued the timestamp server's certificate, up to its root. Needed only
        /// when the server does not send them and the operating system does not trust the root.
        /// </summary>
        public IReadOnlyList<X509Certificate2> TimestampIssuerCertificates { get; set; } = [];
    }
}
