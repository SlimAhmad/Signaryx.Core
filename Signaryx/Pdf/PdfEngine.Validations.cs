// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;
using SimpleSign.Core.Signing;
using SimpleSign.PAdES;
using SimpleSign.PAdES.Inspection;
using SimpleSign.PAdES.Signing;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        private const ulong MaximumPixels = 25_000_000;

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

        // A small PNG file can unpack to gigabytes, so its size in pixels is read before it is unpacked. A JPEG
        // goes into the PDF as it is.
        private static void ValidateImageSize(ReadOnlySpan<byte> image)
        {
            if (IsPng(image) is false || image.Length < 24)
            {
                return;
            }

            ulong width = BinaryPrimitives.ReadUInt32BigEndian(image[16..]);
            ulong height = BinaryPrimitives.ReadUInt32BigEndian(image[20..]);

            if (width * height > MaximumPixels)
            {
                throw new InvalidPdfStampException(
                    message: "Stamp image must be 25 megapixels or fewer.");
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

        private static void ValidateHasSignature(List<PdfSignature> pdfSignatures)
        {
            if (pdfSignatures.Count == 0)
            {
                throw new InvalidPdfException(
                    message: "PDF has no signature to renew.");
            }
        }

        // A new timestamp would make a signature look better proven than it is.
        private static void ValidateSignaturesAreValid(List<PdfSignature> pdfSignatures)
        {
            if (pdfSignatures.Exists(pdfSignature => pdfSignature.Status is not PdfSignatureStatus.Valid))
            {
                throw new InvalidPdfException(
                    message: "PDF has a signature that can't be confirmed, so it can't be renewed.");
            }
        }

        private static void ValidateRenewalLevel(PadesAugmentationResult renewal)
        {
            if (renewal.Level is not AdesBaselineLevel.Archive)
            {
                throw new InvalidOperationException(
                    message: "The renewed seal is weaker than an archive seal.");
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

        // Renewing needs no certificate, so one that expired does not matter here.
        private void ValidateCanRenewSeal()
        {
            if (this.sealOptions?.TimestampServer is null)
            {
                throw new InvalidPdfSealOptionsException(
                    message: "PDF engine has no timestamp server to renew with.");
            }
        }

        private static void ValidateSealOptions(PdfSealOptions sealOptions)
        {
            if (sealOptions is null)
            {
                return;
            }

            ValidateSealOptions(
                (Rule: IsInvalid(sealOptions.Certificate), Parameter: nameof(PdfSealOptions.Certificate)),
                (Rule: HasNoKey(sealOptions), Parameter: nameof(PdfSealOptions.Key)),

                (Rule: IsInvalid(sealOptions.IssuerCertificates),
                    Parameter: nameof(PdfSealOptions.IssuerCertificates)),

                (Rule: IsInvalid(sealOptions.Level), Parameter: nameof(PdfSealOptions.Level)),
                (Rule: HasNoTimestampServer(sealOptions), Parameter: nameof(PdfSealOptions.TimestampServer)),

                (Rule: IsInvalid(sealOptions.TimestampIssuerCertificates),
                    Parameter: nameof(PdfSealOptions.TimestampIssuerCertificates)));
        }

        private static dynamic IsInvalid(X509Certificate2 certificate) => new
        {
            Condition = certificate is null,
            Message = "Certificate is required"
        };

        private static dynamic HasNoKey(PdfSealOptions sealOptions) => new
        {
            Condition = sealOptions.Certificate is { HasPrivateKey: false } && sealOptions.Key is null,
            Message = "Key is required when the certificate has no private key"
        };

        private static dynamic IsInvalid(IReadOnlyList<X509Certificate2> issuerCertificates) => new
        {
            Condition = issuerCertificates is null || issuerCertificates.Contains(null),
            Message = "Certificates are required"
        };

        private static dynamic IsInvalid(PdfSealLevel level) => new
        {
            Condition = Enum.IsDefined(level) is false,
            Message = "Value is not recognized"
        };

        private static dynamic HasNoTimestampServer(PdfSealOptions sealOptions) => new
        {
            Condition = sealOptions.Level is not PdfSealLevel.Basic
                && IsWebAddress(sealOptions.TimestampServer) is false,

            Message = "Web address is required, unless the level is basic"
        };

        private static bool IsWebAddress(Uri address)
        {
            return address is { IsAbsoluteUri: true }
                && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps);
        }

        private static void ValidateSealOptions(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidPdfSealOptionsException =
                new InvalidPdfSealOptionsException(
                    message: "PDF seal options are invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidPdfSealOptionsException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidPdfSealOptionsException.ThrowIfContainsErrors();
        }
    }
}
