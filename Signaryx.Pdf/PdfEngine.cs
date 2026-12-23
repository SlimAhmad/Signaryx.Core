// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;
using SimpleSign.Core.Http;

namespace Signaryx.Pdf
{
    public partial class PdfEngine : IPdfEngine
    {
        private readonly PdfSealOptions sealOptions;
        private readonly PdfCheckOptions checkOptions;
        private readonly SingleClientProvider httpClientProvider;

        /// <param name="sealOptions">How to seal PDFs. Without it, the engine can't seal.</param>
        /// <param name="checkOptions">How to check the signatures in a PDF.</param>
        /// <param name="httpClient">Reaches timestamp servers and certificate issuers.</param>
        public PdfEngine(
            PdfSealOptions sealOptions = null,
            PdfCheckOptions checkOptions = null,
            HttpClient httpClient = null)
        {
            ValidateSealOptions(sealOptions);
            this.sealOptions = sealOptions;
            this.checkOptions = checkOptions ?? new PdfCheckOptions();
            IEnumerable<Uri> privateAddresses = this.checkOptions.PrivateAddresses;

            // The app chose its timestamp server itself, so it may be inside the private network.
            if (sealOptions?.TimestampServer is not null)
            {
                privateAddresses = privateAddresses.Append(sealOptions.TimestampServer);
            }

            this.httpClientProvider =
                CreateHttpClientProvider(httpClient ?? new HttpClient(), privateAddresses);
        }

        public ValueTask<Stream> StampPdfAsync(
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default) =>
        TryCatch<Stream>(async () =>
        {
            using var pdf = new MemoryStream();
            await content.CopyToAsync(pdf, cancellationToken);
            pdf.Position = 0;

            using PdfDocument document = OpenPdf(pdf);
            ValidateIsNotSigned(document);
            ValidatePageExists(document, stamp);
            AllowTransparency(document);
            using XImage image = OpenImage(stamp.Image);
            DrawImage(document.Pages[stamp.PageNumber - 1], image, stamp);

            return await SavePdfAsync(document, cancellationToken);
        });

        private static SingleClientProvider CreateHttpClientProvider(
            HttpClient httpClient,
            IEnumerable<Uri> privateAddresses)
        {
            ILookup<bool, Uri> addresses =
                privateAddresses.ToLookup(address => address.IsLoopback);

            return new SingleClientProvider(httpClient)
            {
                OutboundPolicy = new OutboundHttpPolicy
                {
                    LoopbackOrigins = addresses[true]
                        .Select(address => new Uri(address.GetLeftPart(UriPartial.Authority)))
                            .ToList(),

                    PrivateNetworkHosts = addresses[false]
                        .Where(address => address.HostNameType == UriHostNameType.Dns)
                            .Select(address => address.Host)
                                .ToList()
                }
            };
        }

        private static PdfDocument OpenPdf(Stream pdf)
        {
            try
            {
                return PdfReader.Open(pdf, PdfDocumentOpenMode.Modify);
            }
            catch (Exception exception)
            {
                throw new InvalidPdfException(
                    message: "PDF could not be opened. It may be damaged or password protected.",
                    innerException: exception,
                    data: exception.Data);
            }
        }

        // PDF has transparency since version 1.4. In an older document, PDFsharp would draw the transparent
        // part of a signature in black.
        private static void AllowTransparency(PdfDocument document) =>
            document.Version = int.Max(document.Version, 14);

        private static XImage OpenImage(byte[] image)
        {
            ValidateImageFormat(image);
            ValidateImageSize(image);

            try
            {
                return XImage.FromStream(new MemoryStream(image));
            }
            catch (Exception exception)
            {
                throw new InvalidPdfStampException(
                    message: "Stamp image must be a PNG or JPEG image.",
                    innerException: exception,
                    data: exception.Data);
            }
        }

        private static void DrawImage(PdfPage page, XImage image, PdfStamp stamp)
        {
            RemoveUnusableCropBox(page);
            XRect visibleArea = GetVisibleArea(page);
            StraightenMediaBox(page);

            using XGraphics graphics =
                XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);

            XSize visibleSize = TurnToReader(graphics, visibleArea, page.Rotate);

            graphics.DrawImage(image, FitImage(image, stamp, visibleSize));
        }

        // PDFsharp draws on the whole page as it is stored. A reader sees only the crop box, and sees it
        // rotated, so the drawing is moved and turned to match what the reader sees.
        private static XSize TurnToReader(XGraphics graphics, XRect visibleArea, int rotation)
        {
            double left = visibleArea.X;
            double top = graphics.PageSize.Height - visibleArea.Y - visibleArea.Height;
            double right = left + visibleArea.Width;
            double bottom = top + visibleArea.Height;

            switch (((rotation % 360) + 360) % 360)
            {
                case 90:
                    graphics.TranslateTransform(left, bottom);
                    graphics.RotateTransform(-90);

                    return new XSize(visibleArea.Height, visibleArea.Width);

                case 180:
                    graphics.TranslateTransform(right, bottom);
                    graphics.RotateTransform(180);

                    return visibleArea.Size;

                case 270:
                    graphics.TranslateTransform(right, top);
                    graphics.RotateTransform(90);

                    return new XSize(visibleArea.Height, visibleArea.Width);

                default:
                    graphics.TranslateTransform(left, top);

                    return visibleArea.Size;
            }
        }

        // Readers disagree on a crop box that shows nothing of the page: some ignore it, others show a blank
        // page or another paper size. Without it, they all show the whole page.
        private static void RemoveUnusableCropBox(PdfPage page)
        {
            if (page.HasCropBox && IsEmpty(GetCroppedArea(page)))
            {
                page.Elements.Remove("/CropBox");
            }
        }

        private static XRect GetVisibleArea(PdfPage page) =>
            page.HasCropBox ? GetCroppedArea(page) : GetArea(page.MediaBox);

        // PDFsharp adds an empty crop box to a page without one when its CropBox is read.
        private static XRect GetCroppedArea(PdfPage page) =>
            XRect.Intersect(GetArea(page.MediaBox), GetArea(page.CropBoxReadOnly));

        private static bool IsEmpty(XRect area) =>
            area.IsEmpty || area.Width == 0 || area.Height == 0;

        // A box may name any two opposite corners, but PDFsharp only draws when they are in order.
        private static void StraightenMediaBox(PdfPage page) =>
            page.MediaBox = new PdfRectangle(GetArea(page.MediaBox));

        private static XRect GetArea(PdfRectangle box)
        {
            return new XRect(
                new XPoint(box.X1, box.Y1),
                new XPoint(box.X2, box.Y2));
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
