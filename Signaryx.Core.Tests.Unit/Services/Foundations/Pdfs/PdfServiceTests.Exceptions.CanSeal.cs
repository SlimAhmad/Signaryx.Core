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
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnCanSealIfEngineFailsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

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
                broker.CanSealPdfsAsync(randomCancellationToken))
                    .ThrowsAsync(pdfEngineDependencyException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.pdfService.CanSealPdfsAsync(randomCancellationToken);

            PdfDependencyException actualPdfDependencyException =
                await Assert.ThrowsAsync<PdfDependencyException>(
                    canSealPdfsTask.AsTask);

            // then
            actualPdfDependencyException.Should()
                .BeEquivalentTo(expectedPdfDependencyException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnCanSealIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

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
                broker.CanSealPdfsAsync(randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.pdfService.CanSealPdfsAsync(randomCancellationToken);

            PdfDependencyException actualPdfDependencyException =
                await Assert.ThrowsAsync<PdfDependencyException>(
                    canSealPdfsTask.AsTask);

            // then
            actualPdfDependencyException.Should()
                .BeEquivalentTo(expectedPdfDependencyException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfDependencyException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCanSealIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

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
                broker.CanSealPdfsAsync(randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.pdfService.CanSealPdfsAsync(randomCancellationToken);

            PdfServiceException actualPdfServiceException =
                await Assert.ThrowsAsync<PdfServiceException>(
                    canSealPdfsTask.AsTask);

            // then
            actualPdfServiceException.Should()
                .BeEquivalentTo(expectedPdfServiceException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPdfServiceException))),
                        Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnCanSealIfCanceledWhileCanSealingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.CanSealPdfsAsync(inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.pdfService.CanSealPdfsAsync(inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    canSealPdfsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CanSealPdfsAsync(inputCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCanSealIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.pdfService.CanSealPdfsAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                canSealPdfsTask.AsTask);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
