// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Abstractions.Pdfs
{
    public enum PdfSealLevel
    {
        /// <summary>
        /// A timestamp server confirms when the PDF was sealed (PAdES B-T).
        /// </summary>
        Timestamped,

        /// <summary>
        /// Also keeps the evidence that the certificates were valid inside the PDF, so the seal can
        /// still be checked after they expire (PAdES B-LT).
        /// </summary>
        LongTerm,

        /// <summary>
        /// No timestamp server (PAdES B-B). The seal can't be confirmed once the certificate expires.
        /// </summary>
        Basic
    }
}
