// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf.Models.Exceptions;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        private static void ValidatePageExists(PdfDocument document, PdfStamp stamp)
        {
            if (stamp.PageNumber < 1 || stamp.PageNumber > document.PageCount)
            {
                throw new InvalidPdfStampException(
                    message: "PDF does not have the page to stamp.");
            }
        }
    }
}
