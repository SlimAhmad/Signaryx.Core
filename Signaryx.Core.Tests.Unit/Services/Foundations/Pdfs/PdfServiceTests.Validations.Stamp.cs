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
    }
}
