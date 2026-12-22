// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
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
            SKRect area = FindColour(stampedPdf, SKColors.Red);
            area.Left.Should().BeApproximately(0.6f, 0.01f);
            area.Top.Should().BeApproximately(0.15f, 0.01f);
            area.Right.Should().BeApproximately(0.9f, 0.01f);
            area.Bottom.Should().BeApproximately(0.25f, 0.01f);
        }
    }
}
