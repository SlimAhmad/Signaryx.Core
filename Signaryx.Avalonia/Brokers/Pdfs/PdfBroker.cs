// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using PDFtoImage;
using SkiaSharp;

namespace Signaryx.Avalonia.Brokers.Pdfs
{
    internal class PdfBroker : IPdfBroker
    {
        // Drawing takes a while, so it never runs on the thread that keeps the screen responsive.
        public async ValueTask<List<byte[]>> RenderPagesAsync(
            byte[] pdf,
            int width,
            CancellationToken cancellationToken = default)
        {
            return await Task.Run(() => RenderPages(pdf, width, cancellationToken), cancellationToken);
        }

        private static List<byte[]> RenderPages(byte[] pdf, int width, CancellationToken cancellationToken)
        {
            var pages = new List<byte[]>();
            var renderOptions = new RenderOptions(Width: width, WithAnnotations: true, WithAspectRatio: true);

            foreach (SKBitmap bitmap in Conversion.ToImages(pdf, options: renderOptions))
            {
                using (bitmap)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    using SKData image = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);
                    pages.Add(image.ToArray());
                }
            }

            return pages;
        }
    }
}
