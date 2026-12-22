// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf.Models.Exceptions;
using SimpleSign.PAdES.Inspection;
using SimpleSign.PAdES.Signing;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        private static void ValidateIsNotSigned(PdfDocument document)
        {
            if (document.Internals.GetAllObjects().OfType<PdfDictionary>().Any(IsSignature))
            {
                throw new InvalidPdfException(
                    message: "PDF is already signed. Stamping it would break its signatures.");
            }
        }

        // Every PDF signature must say which bytes it covers, wherever the document keeps it.
        private static bool IsSignature(PdfDictionary dictionary)
        {
            return dictionary.Elements.ContainsKey("/ByteRange")
                || dictionary.Elements.GetDictionary("/V")?.Elements.ContainsKey("/ByteRange") is true;
        }

        private static void ValidateIsNotEncrypted(PdfInspectionResult inspection)
        {
            if (inspection.Document.IsEncrypted)
            {
                throw new InvalidPdfException(
                    message: "PDF could not be opened. It may be damaged or password protected.");
            }
        }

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

        private static void ValidateSealLevel(PadesSigningResult signingResult)
        {
            if (signingResult.AchievedLevel != signingResult.RequestedLevel)
            {
                throw new InvalidOperationException(
                    message: "The seal is weaker than the level that was asked for.");
            }
        }

        // Signing a password protected PDF would damage it, and signing one that an earlier signature
        // locked would break that signature.
        private static void ValidateCanBeSealed(PdfInspectionResult inspection)
        {
            ValidateIsNotEncrypted(inspection);

            if (inspection.Document.DocMdpPermissionLevel == 1)
            {
                throw new InvalidPdfException(
                    message: "PDF is locked by an earlier signature, so it can't be sealed.");
            }
        }

        private void ValidateCanSeal()
        {
            if (this.sealOptions is null)
            {
                throw new InvalidPdfSealOptionsException(
                    message: "PDF engine has no certificate to seal with.");
            }

            DateTime now = DateTime.Now;

            if (now < this.sealOptions.Certificate.NotBefore || now > this.sealOptions.Certificate.NotAfter)
            {
                throw new InvalidPdfSealOptionsException(
                    message: "The certificate to seal with has expired or is not valid yet.");
            }
        }
    }
}
