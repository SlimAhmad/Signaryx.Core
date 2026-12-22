// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Pdf
{
    public partial class PdfEngine : IPdfEngine
    {
        public async ValueTask<Stream> StampPdfAsync(
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default)
        {
            using var pdf = new MemoryStream();
            await content.CopyToAsync(pdf, cancellationToken);
            pdf.Position = 0;

            using PdfDocument document = OpenPdf(pdf);
            using XImage image = OpenImage(stamp.Image);

            DrawImage(document.Pages[stamp.PageNumber - 1], image, stamp);

            return await SavePdfAsync(document, cancellationToken);
        }

        private static PdfDocument OpenPdf(Stream pdf) =>
            PdfReader.Open(pdf, PdfDocumentOpenMode.Modify);

        private static XImage OpenImage(byte[] image) =>
            XImage.FromStream(new MemoryStream(image));

        private static void DrawImage(PdfPage page, XImage image, PdfStamp stamp)
        {
            using XGraphics graphics =
                XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

            graphics.DrawImage(image, FitImage(image, stamp, graphics.PageSize));
        }

        private static XRect FitImage(XImage image, PdfStamp stamp, XSize pageSize)
        {
            double areaWidth = stamp.Width * pageSize.Width;
            double areaHeight = stamp.Height * pageSize.Height;

            double scale =
                double.Min(areaWidth / image.PixelWidth, areaHeight / image.PixelHeight);

            double width = image.PixelWidth * scale;
            double height = image.PixelHeight * scale;

            return new XRect(
                x: (stamp.Left * pageSize.Width) + ((areaWidth - width) / 2),
                y: (stamp.Top * pageSize.Height) + ((areaHeight - height) / 2),
                width,
                height);
        }

        private static async ValueTask<Stream> SavePdfAsync(
            PdfDocument document,
            CancellationToken cancellationToken)
        {
            var stampedPdf = new MemoryStream();
            await document.SaveAsync(stampedPdf, closeStream: false);
            cancellationToken.ThrowIfCancellationRequested();
            stampedPdf.Position = 0;

            return stampedPdf;
        }
    }
}
