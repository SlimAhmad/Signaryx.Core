// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Signaryx.Abstractions.Pdfs;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Theory]
        [InlineData(SKEncodedImageFormat.Png)]
        [InlineData(SKEncodedImageFormat.Jpeg)]
        public async Task ShouldStampPdfAsync(SKEncodedImageFormat imageFormat)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] pdf = CreatePdf();
            byte[] originalPdf = [.. pdf];
            using var content = new MemoryStream(pdf);
            PdfStamp stamp = CreateStamp(CreateImage(format: imageFormat));

            // when
            Stream stampedPdf =
                await this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            // then
            stampedPdf.Position.Should().Be(0);
            pdf.Should().Equal(originalPdf);
            FindColour(stampedPdf, SKColors.Blue).Should().NotBe(SKRect.Empty);
            SKRect area = FindColour(stampedPdf, SKColors.Lime);
            area.Left.Should().BeApproximately(0.6f, 0.01f);
            area.Top.Should().BeApproximately(0.15f, 0.01f);
            area.Right.Should().BeApproximately(0.9f, 0.01f);
            area.Bottom.Should().BeApproximately(0.25f, 0.01f);
        }

        [Theory]
        [InlineData("/MediaBox [0 0 400 400] /Rotate 90")]
        [InlineData("/MediaBox [0 0 400 400] /Rotate 180")]
        [InlineData("/MediaBox [0 0 400 400] /Rotate 270")]
        [InlineData("/MediaBox [0 0 400 400] /Rotate -90")]
        [InlineData("/MediaBox [50 100 450 500]")]
        [InlineData("/MediaBox [450 500 50 100]")]
        [InlineData("/MediaBox [-50 -100 350 300] /Rotate 90")]
        [InlineData("/MediaBox [0 0 600 700] /CropBox [50 150 450 550]")]
        [InlineData("/MediaBox [0 0 600 700] /CropBox [50 150 450 550] /Rotate 90")]
        [InlineData("/MediaBox [0 0 700 600] /CropBox [50 150 450 550] /Rotate 180")]
        [InlineData("/MediaBox [0 0 700 600] /CropBox [50 150 450 550] /Rotate 270")]
        [InlineData("/MediaBox [50 150 450 550] /CropBox [0 0 700 600]")]
        [InlineData("/MediaBox [50 150 450 550] /CropBox [0 0 700 600] /Rotate 90")]
        [InlineData("/MediaBox [450 500 50 100] /CropBox [0 0 700 600]")]
        [InlineData("/MediaBox [450 500 50 100] /CropBox [0 0 700 600] /Rotate 270")]
        [InlineData("/MediaBox [-50 -100 450 500] /CropBox [0 0 400 400]")]
        [InlineData("/MediaBox [-50 -100 450 500] /CropBox [0 0 400 400] /Rotate 180")]
        [InlineData("/MediaBox [0 0 600 700] /CropBox [450 550 50 150] /Rotate 90")]
        public async Task ShouldStampPdfWhereReaderSeesItAsync(string pageEntries)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf(pageEntries));
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            Stream stampedPdf =
                await this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            // then
            SKRect area = FindColour(stampedPdf, SKColors.Lime);
            area.Left.Should().BeApproximately(0.6f, 0.01f);
            area.Top.Should().BeApproximately(0.125f, 0.01f);
            area.Right.Should().BeApproximately(0.9f, 0.01f);
            area.Bottom.Should().BeApproximately(0.275f, 0.01f);
        }

        // Readers disagree on a page with an empty crop box: some fall back to the whole page, others show a
        // blank page or another paper size.
        [Theory]
        [InlineData("/MediaBox [0 0 400 600]")]
        [InlineData("/MediaBox [0 0 400 600] /CropBox [0 0 0 0]")]
        [InlineData("/MediaBox [0 0 400 600] /CropBox [500 700 600 800]")]
        public async Task ShouldStampPdfWithoutUnusableCropBoxAsync(string pageEntries)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf(pageEntries));
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            Stream stampedPdf =
                await this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            // then
            using PdfDocument document = PdfReader.Open(stampedPdf, PdfDocumentOpenMode.Import);
            document.Pages[0].Elements.ContainsKey("/CropBox").Should().BeFalse();
        }

        [Theory]
        [InlineData("%PDF-1.3")]
        [InlineData("%PDF-1.7")]
        public async Task ShouldKeepPageVisibleThroughTransparentImageAsync(string pdfVersion)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] pdf = CreatePdf();
            Encoding.ASCII.GetBytes(pdfVersion).CopyTo(pdf, index: 0);
            using var content = new MemoryStream(pdf);
            using var bitmap = new SKBitmap(width: 40, height: 60);
            bitmap.Erase(SKColors.Transparent);
            using SKData transparentImage = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);
            PdfStamp stamp = CreateStamp(transparentImage.ToArray());
            stamp.Left = 0;
            stamp.Top = 0;
            stamp.Width = 1;
            stamp.Height = 1;

            // when
            Stream stampedPdf =
                await this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            // then
            FindColour(stampedPdf, SKColors.Blue).Should().NotBe(SKRect.Empty);
        }
    }
}
