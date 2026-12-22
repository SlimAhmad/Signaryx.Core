// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Pdf.Models.Exceptions;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        public async Task ShouldThrowValidationExceptionOnStampIfPageDoesNotExistAsync(int invalidPageNumber)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            PdfStamp stamp = CreateStamp(CreateImage());
            stamp.PageNumber = invalidPageNumber;

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(stampPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.Message.Should().Be("PDF engine validation error occurred, fix the errors and try again.");

            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfStampException>()
                .Which.Message.Should().Be("PDF does not have the page to stamp.");
        }

        [Theory]
        [MemberData(nameof(InvalidImages))]
        public async Task ShouldThrowValidationExceptionOnStampIfImageIsInvalidAsync(byte[] invalidImage)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            PdfStamp stamp = CreateStamp(invalidImage);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(stampPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.Message.Should().Be("PDF engine validation error occurred, fix the errors and try again.");

            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfStampException>()
                .Which.Message.Should().Be("Stamp image must be a PNG or JPEG image.");
        }

        public static TheoryData<byte[]> InvalidImages()
        {
            byte[] image = CreateImage();

            byte[][] invalidImages =
            [
                null,
                [],
                [1, 2, 3],
                CreatePdf(),
                image[..(image.Length / 2)]
            ];

            return new TheoryData<byte[]>(invalidImages);
        }
    }
}
