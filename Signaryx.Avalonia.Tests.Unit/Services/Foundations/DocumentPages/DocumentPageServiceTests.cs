// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using PDFtoImage.Exceptions;
using Signaryx.Avalonia.Brokers.Loggings;
using Signaryx.Avalonia.Brokers.Pdfs;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions;
using Signaryx.Avalonia.Services.Foundations.DocumentPages;
using Xeptions;

namespace Signaryx.Avalonia.Tests.Unit.Services.Foundations.DocumentPages
{
    public class DocumentPageServiceTests
    {
        private readonly Mock<IPdfBroker> pdfBrokerMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly IDocumentPageService documentPageService;

        public DocumentPageServiceTests()
        {
            this.documentPageService = new DocumentPageService(
                pdfBroker: this.pdfBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        [Fact]
        public async Task ShouldRetrieveDocumentPagesAsync()
        {
            // given
            byte[] document = Guid.NewGuid().ToByteArray();
            byte[] firstImage = Guid.NewGuid().ToByteArray();
            byte[] secondImage = Guid.NewGuid().ToByteArray();

            List<DocumentPage> expectedPages =
            [
                new DocumentPage { Number = 1, Image = firstImage },
                new DocumentPage { Number = 2, Image = secondImage }
            ];

            this.pdfBrokerMock.Setup(broker =>
                broker.RenderPagesAsync(document, 1200, TestToken))
                    .ReturnsAsync([firstImage, secondImage]);

            // when
            List<DocumentPage> actualPages =
                await this.documentPageService.RetrieveDocumentPagesAsync(document, TestToken);

            // then
            actualPages.Should().BeEquivalentTo(expectedPages);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        public async Task ShouldThrowValidationExceptionIfDocumentIsMissingAndLogItAsync(int? length)
        {
            // given
            byte[] missingDocument = length is null ? null : new byte[length.Value];

            var expectedException =
                new DocumentPageValidationException(
                    message: "Document page validation error occurred, fix the errors and try again.",
                    innerException: new InvalidDocumentPageException(message: "Document is required."));

            // when
            var actualException = await Assert.ThrowsAsync<DocumentPageValidationException>(
                () => this.documentPageService.RetrieveDocumentPagesAsync(missingDocument, TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
            VerifyLoggedOnce(actualException);
            this.pdfBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionIfDocumentIsUnreadableAndLogItAsync()
        {
            // given
            var pdfInvalidFormatException = new PdfInvalidFormatException();
            SetupFailure(pdfInvalidFormatException);

            var expectedException =
                new DocumentPageDependencyValidationException(
                    message: "Document page dependency validation error occurred, fix the errors and try again.",
                    innerException: new UnreadableDocumentPageException(
                        message: "Document can't be shown.",
                        innerException: pdfInvalidFormatException,
                        data: pdfInvalidFormatException.Data));

            // when
            var actualException = await Assert.ThrowsAsync<DocumentPageDependencyValidationException>(
                () => this.documentPageService.RetrieveDocumentPagesAsync([1], TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
            VerifyLoggedOnce(actualException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(Guid.NewGuid().ToString());
            SetupFailure(serviceException);

            var expectedException =
                new DocumentPageServiceException(
                    message: "Document page service error occurred, contact support.",
                    innerException: new FailedDocumentPageServiceException(
                        message: "Failed document page service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data));

            // when
            var actualException = await Assert.ThrowsAsync<DocumentPageServiceException>(
                () => this.documentPageService.RetrieveDocumentPagesAsync([1], TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
            VerifyLoggedOnce(actualException);
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<DocumentPage>> canceledTask =
                this.documentPageService.RetrieveDocumentPagesAsync([1], canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(canceledTask.AsTask);
            this.pdfBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private void SetupFailure(Exception exception)
        {
            this.pdfBrokerMock.Setup(broker =>
                broker.RenderPagesAsync(It.IsAny<byte[]>(), It.IsAny<int>(), TestToken))
                    .ThrowsAsync(exception);
        }

        private void VerifyLoggedOnce(Exception actualException)
        {
            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
