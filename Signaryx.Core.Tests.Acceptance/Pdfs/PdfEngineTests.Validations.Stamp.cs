// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Buffers.Binary;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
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
            actualPdfEngineValidationException.Message.Should()
                .Be("PDF engine validation error occurred, fix the errors and try again.");

            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfStampException>()
                .Which.Message.Should().Be("PDF does not have the page to stamp.");
        }

        [Theory]
        [InlineData(5001, 5000)]
        [InlineData(int.MaxValue, int.MaxValue)]
        public async Task ShouldThrowValidationExceptionOnStampIfImageHasTooManyPixelsAsync(int width, int height)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            byte[] invalidImage = CreateImage();
            BinaryPrimitives.WriteInt32BigEndian(invalidImage.AsSpan(start: 16), width);
            BinaryPrimitives.WriteInt32BigEndian(invalidImage.AsSpan(start: 20), height);
            PdfStamp stamp = CreateStamp(invalidImage);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(stampPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfStampException>()
                .Which.Message.Should().Be("Stamp image must be 25 megapixels or fewer.");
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
            actualPdfEngineValidationException.Message.Should()
                .Be("PDF engine validation error occurred, fix the errors and try again.");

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

        [Theory]
        [MemberData(nameof(InvalidPdfs))]
        public async Task ShouldThrowValidationExceptionOnStampIfPdfCanNotBeOpenedAsync(byte[] invalidPdf)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(invalidPdf);
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(stampPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.Message.Should()
                .Be("PDF engine validation error occurred, fix the errors and try again.");

            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfException>()
                .Which.Message.Should().Be("PDF could not be opened. It may be damaged or password protected.");
        }

        public static TheoryData<byte[]> InvalidPdfs()
        {
            byte[] pdf = CreatePdf();

            byte[][] invalidPdfs =
            [
                [],
                [1, 2, 3],
                pdf[..(pdf.Length / 2)],
                CreateProtectedPdf(userPassword: "user", ownerPassword: "owner"),
                CreateProtectedPdf(userPassword: "", ownerPassword: "owner")
            ];

            return new TheoryData<byte[]>(invalidPdfs);
        }

        [Theory]
        [MemberData(nameof(SignedPdfs))]
        public async Task ShouldThrowValidationExceptionOnStampIfPdfIsSignedAsync(byte[] signedPdf)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(signedPdf);
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(stampPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.Message.Should()
                .Be("PDF engine validation error occurred, fix the errors and try again.");

            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfException>()
                .Which.Message.Should().Be("PDF is already signed. Stamping it would break its signatures.");
        }

        public static TheoryData<byte[]> SignedPdfs()
        {
            const string Signature =
                "<< /Type /Sig /Filter /Adobe.PPKLite /ByteRange [0 0 0 0] /Contents <00> >>";

            byte[][] signedPdfs =
            [
                CreatePdf(
                    catalogEntries: "/AcroForm << /Fields [5 0 R] >>",
                    extraObjects: ["<< /FT /Sig /T (Company) /V 6 0 R >>", Signature]),

                CreatePdf(
                    catalogEntries: "/AcroForm << /Fields [5 0 R] >>",
                    extraObjects:
                    [
                        "<< /FT /Sig /T (Company) /Kids [6 0 R] >>",
                        "<< /T (First) /Parent 5 0 R /V 7 0 R >>",
                        Signature
                    ]),

                CreatePdf(
                    catalogEntries: "/Perms << /DocMDP 5 0 R >>",
                    extraObjects: [Signature])
            ];

            return new TheoryData<byte[]>(signedPdfs);
        }
    }
}
