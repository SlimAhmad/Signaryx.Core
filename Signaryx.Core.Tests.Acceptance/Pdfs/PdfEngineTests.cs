// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using PDFtoImage;
using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Tests.Acceptance.Brokers;
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Checks;
using Signaryx.Pdf.Models.Seals;
using SimpleSign.PAdES;
using SimpleSign.PAdES.Signing;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests : IClassFixture<CertificateAuthorityBroker>
    {
        private readonly CertificateAuthorityBroker certificateAuthorityBroker;
        private readonly IPdfEngine pdfEngine;

        public PdfEngineTests(CertificateAuthorityBroker certificateAuthorityBroker)
        {
            this.certificateAuthorityBroker = certificateAuthorityBroker;

            this.pdfEngine = new PdfEngine(
                checkOptions: new PdfCheckOptions
                {
                    TrustedRoots = [certificateAuthorityBroker.RootCertificate],
                    PrivateAddresses = [certificateAuthorityBroker.Address]
                });
        }

        private static PdfStamp CreateStamp(byte[] image)
        {
            return new PdfStamp
            {
                Image = image,
                PageNumber = 1,
                Left = 0.6,
                Top = 0.1,
                Width = 0.3,
                Height = 0.2
            };
        }

        private static byte[] CreateImage(
            int width = 40,
            int height = 20,
            SKEncodedImageFormat format = SKEncodedImageFormat.Png)
        {
            using var bitmap = new SKBitmap(width, height);
            bitmap.Erase(SKColors.Red);
            using SKData data = bitmap.Encode(format, quality: 100);

            return data.ToArray();
        }

        // Draws a blue square in the middle of the page and leaves the page's coordinates changed, as some
        // PDF producers do.
        private static byte[] CreatePdf(
            string pageEntries = "/MediaBox [0 0 400 600]",
            string catalogEntries = "",
            params string[] extraObjects)
        {
            string drawing = "0 0 1 rg 190 290 20 20 re f 0.5 0 0 -0.5 30 40 cm";

            string[] objects =
            [
                $"<< /Type /Catalog /Pages 2 0 R {catalogEntries} >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                $"<< /Type /Page /Parent 2 0 R /Resources << >> /Contents 4 0 R {pageEntries} >>",
                $"<< /Length {drawing.Length} >>\nstream\n{drawing}\nendstream",
                .. extraObjects
            ];

            var pdf = new StringBuilder("%PDF-1.7\n");
            var offsets = new StringBuilder();

            foreach ((int index, string body) in objects.Index())
            {
                offsets.Append(CultureInfo.InvariantCulture, $"{pdf.Length:D10} 00000 n \n");
                pdf.Append(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n{body}\nendobj\n");
            }

            int crossReferenceOffset = pdf.Length;
            int objectCount = objects.Length + 1;

            pdf.Append(CultureInfo.InvariantCulture, $"xref\n0 {objectCount}\n0000000000 65535 f \n{offsets}");
            pdf.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {objectCount} /Root 1 0 R >>\n");
            pdf.Append(CultureInfo.InvariantCulture, $"startxref\n{crossReferenceOffset}\n%%EOF\n");

            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        // Shows the first page as a reader does and returns the area of a colour, as fractions of the page.
        private static SKRect FindColour(Stream pdf, SKColor colour)
        {
            using var copy = new MemoryStream();
            pdf.Position = 0;
            pdf.CopyTo(copy);

            using SKBitmap page =
                Conversion.ToImage(copy.ToArray(), page: 0, options: new RenderOptions(Dpi: 72));

            SKPointI[] points = Enumerable.Range(0, page.Width * page.Height)
                .Select(index => new SKPointI(index % page.Width, index / page.Width))
                    .Where(point => IsSimilar(page.GetPixel(point.X, point.Y), colour))
                        .ToArray();

            return points.Length == 0
                ? SKRect.Empty
                : new SKRect(
                    left: (float)points.Min(point => point.X) / page.Width,
                    top: (float)points.Min(point => point.Y) / page.Height,
                    right: (float)(points.Max(point => point.X) + 1) / page.Width,
                    bottom: (float)(points.Max(point => point.Y) + 1) / page.Height);
        }

        private static bool IsSimilar(SKColor first, SKColor second)
        {
            return int.Abs(first.Red - second.Red) < 60
                && int.Abs(first.Green - second.Green) < 60
                && int.Abs(first.Blue - second.Blue) < 60;
        }

        private PdfEngine CreateSealingPdfEngine(
            PdfSealLevel level = PdfSealLevel.Timestamped,
            X509Certificate2 certificate = null,
            IPdfSealKey key = null,
            Uri timestampServer = null)
        {
            X509Certificate2 rootCertificate = this.certificateAuthorityBroker.RootCertificate;

            return new PdfEngine(
                new PdfSealOptions
                {
                    Certificate = certificate ?? this.certificateAuthorityBroker.IssueCertificate("Acme"),
                    IssuerCertificates = [rootCertificate],
                    Key = key,
                    Level = level,
                    TimestampServer = timestampServer ?? this.certificateAuthorityBroker.TimestampServer,
                    TimestampIssuerCertificates = [rootCertificate]
                },
                new PdfCheckOptions
                {
                    TrustedRoots = [rootCertificate],
                    PrivateAddresses = [this.certificateAuthorityBroker.Address]
                });
        }

        // Stands in for a key vault, which signs without giving the key away.
        private class VaultKey : IPdfSealKey
        {
            private readonly RSA key;

            public VaultKey(X509Certificate2 certificate) =>
                this.key = certificate.GetRSAPrivateKey();

            public async ValueTask<byte[]> SignHashAsync(
                ReadOnlyMemory<byte> hash,
                HashAlgorithmName hashAlgorithm,
                CancellationToken cancellationToken = default) =>
                this.key.SignHash(hash.Span, hashAlgorithm, RSASignaturePadding.Pkcs1);
        }

        private async Task<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream pdf,
            CancellationToken cancellationToken)
        {
            pdf.Position = 0;

            return await this.pdfEngine.CheckPdfSignaturesAsync(pdf, cancellationToken);
        }

        private async Task<byte[]> SignPdfAsync(
            byte[] pdf,
            CertificationLevel? certificationLevel = null,
            CancellationToken cancellationToken = default)
        {
            using X509Certificate2 certificate =
                this.certificateAuthorityBroker.IssueCertificate("Someone Else");

            PadesSignerBuilder signer = PadesSigner.Document(pdf)
                .WithCertificate(certificate, [this.certificateAuthorityBroker.RootCertificate]);

            signer = certificationLevel is null
                ? signer
                : signer.AsCertification(certificationLevel.Value);

            return await signer.SignAsync(cancellationToken);
        }

        // Changes a byte that the signature covers.
        private static byte[] ChangePdf(byte[] signedPdf)
        {
            byte[] changedPdf = [.. signedPdf];
            changedPdf[changedPdf.AsSpan().IndexOf("0 0 1 rg"u8)] = (byte)'1';

            return changedPdf;
        }

        // Adds new page content after the signed part, as an editor does when it saves a signed PDF.
        private static byte[] ExtendPdf(byte[] signedPdf)
        {
            string pdf = Encoding.Latin1.GetString(signedPdf) + "\n";
            string previousOffset = Regex.Matches(pdf, @"startxref\s+(\d+)").Last().Groups[1].Value;
            string size = Regex.Matches(pdf, @"/Size (\d+)").Last().Groups[1].Value;
            string drawing = "1 0 0 rg 0 0 400 600 re f";
            int contentOffset = pdf.Length;
            pdf += $"4 0 obj\n<< /Length {drawing.Length} >>\nstream\n{drawing}\nendstream\nendobj\n";
            int crossReferenceOffset = pdf.Length;
            pdf += $"xref\n4 1\n{contentOffset:D10} 00000 n \n";
            pdf += $"trailer\n<< /Size {size} /Root 1 0 R /Prev {previousOffset} >>\n";
            pdf += $"startxref\n{crossReferenceOffset}\n%%EOF\n";

            return Encoding.Latin1.GetBytes(pdf);
        }

        private static byte[] CreateProtectedPdf(string userPassword, string ownerPassword)
        {
            using var document = new PdfDocument();
            document.AddPage();
            document.SecuritySettings.UserPassword = userPassword;
            document.SecuritySettings.OwnerPassword = ownerPassword;
            using var pdf = new MemoryStream();
            document.Save(pdf);

            return pdf.ToArray();
        }
    }
}
