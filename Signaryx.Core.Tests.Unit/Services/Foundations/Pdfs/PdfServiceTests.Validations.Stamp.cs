// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream nullContent = null;
            PdfStamp someStamp = CreateRandomStamp();

            var nullPdfContentException =
                new NullPdfContentException(
                    message: "PDF content is null.");

            var expectedPdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: nullPdfContentException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    nullContent, someStamp, randomCancellationToken);

            PdfValidationException actualPdfValidationException =
                await Assert.ThrowsAsync<PdfValidationException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfValidationException.Should()
                .BeEquivalentTo(expectedPdfValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(
                    It.IsAny<Stream>(), It.IsAny<PdfStamp>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampIfStampIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            PdfStamp nullStamp = null;

            var nullPdfStampException =
                new NullPdfStampException(
                    message: "PDF stamp is null.");

            var expectedPdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: nullPdfStampException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, nullStamp, randomCancellationToken);

            PdfValidationException actualPdfValidationException =
                await Assert.ThrowsAsync<PdfValidationException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfValidationException.Should()
                .BeEquivalentTo(expectedPdfValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(
                    It.IsAny<Stream>(), It.IsAny<PdfStamp>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(new byte[0])]
        public async Task ShouldThrowValidationExceptionOnStampIfPdfIsInvalidAndLogItAsync(byte[] invalidImage)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream invalidContent = CreateInvalidStream();

            var invalidStamp = new PdfStamp
            {
                Image = invalidImage,
                PageNumber = 0,
                Left = -0.1,
                Top = 1,
                Width = 0,
                Height = -0.1
            };

            var invalidPdfException =
                new InvalidPdfException(
                    message: "PDF is invalid, fix the errors and try again.");

            invalidPdfException.AddData(
                key: nameof(Stream.CanRead),
                values: "Stream must be readable");

            invalidPdfException.AddData(
                key: nameof(Stream.Length),
                values: "Content is required");

            invalidPdfException.AddData(
                key: nameof(Stream.Position),
                values: "Stream must be at its start");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Image),
                values: "Image is required");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.PageNumber),
                values: "Value must be 1 or more");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Left),
                values: "Value must be from 0 up to 1");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Top),
                values: "Value must be from 0 up to 1");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Width),
                values: "Value must be more than 0 and stay on the page");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Height),
                values: "Value must be more than 0 and stay on the page");

            var expectedPdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: invalidPdfException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    invalidContent, invalidStamp, randomCancellationToken);

            PdfValidationException actualPdfValidationException =
                await Assert.ThrowsAsync<PdfValidationException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfValidationException.Should()
                .BeEquivalentTo(expectedPdfValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(
                    It.IsAny<Stream>(), It.IsAny<PdfStamp>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(0.51)]
        [InlineData(double.PositiveInfinity)]
        public async Task ShouldThrowValidationExceptionOnStampIfStampLeavesPageAndLogItAsync(double invalidLength)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            PdfStamp invalidStamp = CreateRandomStamp();
            invalidStamp.Left = 0.5;
            invalidStamp.Top = 0.5;
            invalidStamp.Width = invalidLength;
            invalidStamp.Height = invalidLength;

            var invalidPdfException =
                new InvalidPdfException(
                    message: "PDF is invalid, fix the errors and try again.");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Width),
                values: "Value must be more than 0 and stay on the page");

            invalidPdfException.AddData(
                key: nameof(PdfStamp.Height),
                values: "Value must be more than 0 and stay on the page");

            var expectedPdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: invalidPdfException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, invalidStamp, randomCancellationToken);

            PdfValidationException actualPdfValidationException =
                await Assert.ThrowsAsync<PdfValidationException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfValidationException.Should()
                .BeEquivalentTo(expectedPdfValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(
                    It.IsAny<Stream>(), It.IsAny<PdfStamp>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
