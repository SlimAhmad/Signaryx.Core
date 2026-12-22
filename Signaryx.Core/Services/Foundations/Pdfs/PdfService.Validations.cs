// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;

namespace Signaryx.Core.Services.Foundations.Pdfs
{
    internal partial class PdfService
    {
        private static void ValidatePdfOnStamp(Stream content, PdfStamp stamp)
        {
            ValidateContentIsNotNull(content);
            ValidateStampIsNotNull(stamp);
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullPdfContentException(
                    message: "PDF content is null.");
            }
        }

        private static void ValidateStampIsNotNull(PdfStamp stamp)
        {
            if (stamp is null)
            {
                throw new NullPdfStampException(
                    message: "PDF stamp is null.");
            }
        }
    }
}
