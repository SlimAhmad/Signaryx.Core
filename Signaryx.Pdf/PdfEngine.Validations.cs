// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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

        private static void ValidateImageFormat(byte[] image)
        {
            if (IsPng(image) is false && IsJpeg(image) is false)
            {
                throw new InvalidPdfStampException(
                    message: "Stamp image must be a PNG or JPEG image.");
            }
        }

        private static bool IsPng(ReadOnlySpan<byte> image) =>
            image.StartsWith<byte>([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

        private static bool IsJpeg(ReadOnlySpan<byte> image) =>
            image.StartsWith<byte>([0xFF, 0xD8, 0xFF]);
    }
}
