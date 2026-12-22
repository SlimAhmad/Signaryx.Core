// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnStampIfEngineRefusesPdfAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var pdfEngineValidationException =
                new PdfEngineValidationException(
                    message: GetRandomString(),
                    innerException: new Xeption(message: GetRandomString()),
                    data: new Dictionary<string, List<string>>
                    {
                        ["ErrorCode"] = ["EngineError"]
                    });

            var refusedPdfException =
                new RefusedPdfException(
                    message: "PDF engine refused the PDF, fix the errors and try again.",
                    innerException: pdfEngineValidationException,
                    data: pdfEngineValidationException.Data);

            var expectedPdfDependencyValidationException =
                new PdfDependencyValidationException(
                    message: "PDF dependency validation error occurred, fix the errors and try again.",
                    innerException: refusedPdfException);

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken))
                    .ThrowsAsync(pdfEngineValidationException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, someStamp, randomCancellationToken);

            PdfDependencyValidationException actualPdfDependencyValidationException =
                await Assert.ThrowsAsync<PdfDependencyValidationException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfDependencyValidationException.Should()
                .BeEquivalentTo(expectedPdfDependencyValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStampIfEngineFailsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var pdfEngineDependencyException =
                new PdfEngineDependencyException(
                    message: GetRandomString(),
                    innerException: new Xeption(message: GetRandomString()),
                    data: new Dictionary<string, List<string>>
                    {
                        ["ErrorCode"] = ["EngineError"]
                    });

            var failedPdfEngineException =
                new FailedPdfEngineException(
                    message: "Failed PDF engine error occurred, contact support.",
                    innerException: pdfEngineDependencyException,
                    data: pdfEngineDependencyException.Data);

            var expectedPdfDependencyException =
                new PdfDependencyException(
                    message: "PDF dependency error occurred, contact support.",
                    innerException: failedPdfEngineException);

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken))
                    .ThrowsAsync(pdfEngineDependencyException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, someStamp, randomCancellationToken);

            PdfDependencyException actualPdfDependencyException =
                await Assert.ThrowsAsync<PdfDependencyException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfDependencyException.Should()
                .BeEquivalentTo(expectedPdfDependencyException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStampIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutPdfException =
                new TimeoutPdfException(
                    message: "Failed PDF timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedPdfDependencyException =
                new PdfDependencyException(
                    message: "PDF dependency error occurred, contact support.",
                    innerException: timeoutPdfException);

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, someStamp, randomCancellationToken);

            PdfDependencyException actualPdfDependencyException =
                await Assert.ThrowsAsync<PdfDependencyException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfDependencyException.Should()
                .BeEquivalentTo(expectedPdfDependencyException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStampIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceError" });

            var failedPdfServiceException =
                new FailedPdfServiceException(
                    message: "Failed PDF service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedPdfServiceException =
                new PdfServiceException(
                    message: "PDF service error occurred, contact support.",
                    innerException: failedPdfServiceException);

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, someStamp, randomCancellationToken);

            PdfServiceException actualPdfServiceException =
                await Assert.ThrowsAsync<PdfServiceException>(
                    stampPdfTask.AsTask);

            // then
            actualPdfServiceException.Should()
                .BeEquivalentTo(expectedPdfServiceException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(someContent, someStamp, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfServiceException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnStampIfCanceledWhileStampingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.StampPdfAsync(someContent, someStamp, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, someStamp, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    stampPdfTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(someContent, someStamp, inputCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnStampIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfService.StampPdfAsync(
                    someContent, someStamp, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                stampPdfTask.AsTask);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
