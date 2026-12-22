// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Pdf;
using SkiaSharp;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldStampPdfAtPageEdgeThroughServiceAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf("/MediaBox [0 0 400 400] /Rotate 90"));
            PdfStamp stamp = CreateStamp(CreateImage(width: 20, height: 20));
            stamp.Left = 0.6666667;
            stamp.Top = 0.6666667;
            stamp.Width = 0.3333334;
            stamp.Height = 0.3333334;

            // when
            Stream stampedPdf =
                await CreatePdfService().StampPdfAsync(content, stamp, cancellationToken);

            // then
            SKRect area = FindColour(stampedPdf, SKColors.Red);
            area.Left.Should().BeApproximately(0.667f, 0.01f);
            area.Top.Should().BeApproximately(0.667f, 0.01f);
            area.Right.Should().BeApproximately(1f, 0.01f);
            area.Bottom.Should().BeApproximately(1f, 0.01f);
        }

        [Theory]
        [MemberData(nameof(SignedPdfs))]
        public async Task ShouldThrowDependencyValidationExceptionThroughServiceIfPdfIsSignedAsync(
            byte[] signedPdf)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(signedPdf);
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            ValueTask<Stream> stampPdfTask =
                CreatePdfService().StampPdfAsync(content, stamp, cancellationToken);

            PdfDependencyValidationException actualException =
                await Assert.ThrowsAsync<PdfDependencyValidationException>(stampPdfTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<RefusedPdfException>()
                .Which.InnerException.Should().BeOfType<PdfEngineValidationException>()
                    .Which.InnerException.Message.Should()
                        .Be("PDF is already signed. Stamping it would break its signatures.");
        }

        private static IPdfService CreatePdfService()
        {
            return new PdfService(
                pdfEngineBroker: new PdfEngineBroker(new PdfEngine()),
                loggingBroker: new LoggingBroker(NullLogger<LoggingBroker>.Instance));
        }
    }
}
