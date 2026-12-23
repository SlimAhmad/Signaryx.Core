// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRenewIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream nullContent = null;

            var nullPdfContentException =
                new NullPdfContentException(
                    message: "PDF content is null.");

            var expectedPdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: nullPdfContentException);

            // when
            ValueTask<Stream> renewPdfSealTask =
                this.pdfService.RenewPdfSealAsync(nullContent, randomCancellationToken);

            PdfValidationException actualPdfValidationException =
                await Assert.ThrowsAsync<PdfValidationException>(
                    renewPdfSealTask.AsTask);

            // then
            actualPdfValidationException.Should()
                .BeEquivalentTo(expectedPdfValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.RenewPdfSealAsync(
                    It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRenewIfPdfIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream invalidContent = CreateInvalidStream();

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

            var expectedPdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: invalidPdfException);

            // when
            ValueTask<Stream> renewPdfSealTask =
                this.pdfService.RenewPdfSealAsync(invalidContent, randomCancellationToken);

            PdfValidationException actualPdfValidationException =
                await Assert.ThrowsAsync<PdfValidationException>(
                    renewPdfSealTask.AsTask);

            // then
            actualPdfValidationException.Should()
                .BeEquivalentTo(expectedPdfValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.RenewPdfSealAsync(
                    It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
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
