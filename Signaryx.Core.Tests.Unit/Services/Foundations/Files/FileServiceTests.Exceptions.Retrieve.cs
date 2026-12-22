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
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Files
{
    public partial class FileServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfAccessIsRefusedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFileReference = GetRandomString();
            var unauthorizedAccessException = new UnauthorizedAccessException(GetRandomString());
            unauthorizedAccessException.Data.Add("ErrorCode", new List<string> { "AccessError" });

            var failedFileStorageException =
                new FailedFileStorageException(
                    message: "Failed file storage error occurred, contact support.",
                    innerException: unauthorizedAccessException,
                    data: unauthorizedAccessException.Data);

            var expectedFileDependencyException =
                new FileDependencyException(
                    message: "File dependency error occurred, contact support.",
                    innerException: failedFileStorageException);

            this.fileBrokerMock.Setup(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken))
                    .ThrowsAsync(unauthorizedAccessException);

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    someFileReference, randomCancellationToken);

            FileDependencyException actualFileDependencyException =
                await Assert.ThrowsAsync<FileDependencyException>(
                    retrieveFileTask.AsTask);

            // then
            actualFileDependencyException.Should()
                .BeEquivalentTo(expectedFileDependencyException);

            this.fileBrokerMock.Verify(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedFileDependencyException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfStorageErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFileReference = GetRandomString();
            var ioException = new IOException(message: GetRandomString());
            ioException.Data.Add("ErrorCode", new List<string> { "IOError" });

            var failedFileStorageException =
                new FailedFileStorageException(
                    message: "Failed file storage error occurred, contact support.",
                    innerException: ioException,
                    data: ioException.Data);

            var expectedFileDependencyException =
                new FileDependencyException(
                    message: "File dependency error occurred, contact support.",
                    innerException: failedFileStorageException);

            this.fileBrokerMock.Setup(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken))
                    .ThrowsAsync(ioException);

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    someFileReference, randomCancellationToken);

            FileDependencyException actualFileDependencyException =
                await Assert.ThrowsAsync<FileDependencyException>(
                    retrieveFileTask.AsTask);

            // then
            actualFileDependencyException.Should()
                .BeEquivalentTo(expectedFileDependencyException);

            this.fileBrokerMock.Verify(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileDependencyException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFileReference = GetRandomString();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutFileException =
                new TimeoutFileException(
                    message: "Failed file timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedFileDependencyException =
                new FileDependencyException(
                    message: "File dependency error occurred, contact support.",
                    innerException: timeoutFileException);

            this.fileBrokerMock.Setup(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    someFileReference, randomCancellationToken);

            FileDependencyException actualFileDependencyException =
                await Assert.ThrowsAsync<FileDependencyException>(
                    retrieveFileTask.AsTask);

            // then
            actualFileDependencyException.Should()
                .BeEquivalentTo(expectedFileDependencyException);

            this.fileBrokerMock.Verify(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileDependencyException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFileReference = GetRandomString();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceError" });

            var failedFileServiceException =
                new FailedFileServiceException(
                    message: "Failed file service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedFileServiceException =
                new FileServiceException(
                    message: "File service error occurred, contact support.",
                    innerException: failedFileServiceException);

            this.fileBrokerMock.Setup(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    someFileReference, randomCancellationToken);

            FileServiceException actualFileServiceException =
                await Assert.ThrowsAsync<FileServiceException>(
                    retrieveFileTask.AsTask);

            // then
            actualFileServiceException.Should()
                .BeEquivalentTo(expectedFileServiceException);

            this.fileBrokerMock.Verify(broker =>
                broker.ReadFileAsync(someFileReference, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileServiceException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveIfCanceledWhileReadingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            string someFileReference = GetRandomString();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.fileBrokerMock.Setup(broker =>
                broker.ReadFileAsync(someFileReference, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    someFileReference, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveFileTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.fileBrokerMock.Verify(broker =>
                broker.ReadFileAsync(someFileReference, inputCancellationToken),
                    Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            string someFileReference = GetRandomString();

            // when
            ValueTask<Stream> retrieveFileTask =
                this.fileService.RetrieveFileAsync(
                    someFileReference, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveFileTask.AsTask);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
