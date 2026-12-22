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
        public async Task ShouldThrowDependencyValidationExceptionOnCheckIfEngineRefusesPdfAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();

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
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(pdfEngineValidationException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfService.CheckPdfSignaturesAsync(someContent, randomCancellationToken);

            PdfDependencyValidationException actualPdfDependencyValidationException =
                await Assert.ThrowsAsync<PdfDependencyValidationException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualPdfDependencyValidationException.Should()
                .BeEquivalentTo(expectedPdfDependencyValidationException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyValidationException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnCheckIfEngineFailsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();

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
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(pdfEngineDependencyException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfService.CheckPdfSignaturesAsync(someContent, randomCancellationToken);

            PdfDependencyException actualPdfDependencyException =
                await Assert.ThrowsAsync<PdfDependencyException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualPdfDependencyException.Should()
                .BeEquivalentTo(expectedPdfDependencyException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnCheckIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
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
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfService.CheckPdfSignaturesAsync(someContent, randomCancellationToken);

            PdfDependencyException actualPdfDependencyException =
                await Assert.ThrowsAsync<PdfDependencyException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualPdfDependencyException.Should()
                .BeEquivalentTo(expectedPdfDependencyException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCheckIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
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
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfService.CheckPdfSignaturesAsync(someContent, randomCancellationToken);

            PdfServiceException actualPdfServiceException =
                await Assert.ThrowsAsync<PdfServiceException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualPdfServiceException.Should()
                .BeEquivalentTo(expectedPdfServiceException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfServiceException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnCheckIfCanceledWhileCheckingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Stream someContent = CreateRandomStream();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.CheckPdfSignaturesAsync(someContent, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfService.CheckPdfSignaturesAsync(someContent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CheckPdfSignaturesAsync(someContent, inputCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCheckIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Stream someContent = CreateRandomStream();

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfService.CheckPdfSignaturesAsync(someContent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                checkPdfSignaturesTask.AsTask);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
