// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using PDFtoImage;
using PdfSharp.Pdf;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        private readonly IPdfEngine pdfEngine;

        public PdfEngineTests() =>
            this.pdfEngine = new PdfEngine();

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
