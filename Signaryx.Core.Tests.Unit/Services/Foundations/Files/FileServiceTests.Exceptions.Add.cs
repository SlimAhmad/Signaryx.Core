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
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfAccessIsRefusedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFilePath = GetRandomString();
            Stream someContent = CreateRandomStream();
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
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken))
                    .ThrowsAsync(unauthorizedAccessException);

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, someContent, randomCancellationToken);

            FileDependencyException actualFileDependencyException =
                await Assert.ThrowsAsync<FileDependencyException>(
                    addFileTask.AsTask);

            // then
            actualFileDependencyException.Should()
                .BeEquivalentTo(expectedFileDependencyException);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedFileDependencyException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfStorageErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFilePath = GetRandomString();
            Stream someContent = CreateRandomStream();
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
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken))
                    .ThrowsAsync(ioException);

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, someContent, randomCancellationToken);

            FileDependencyException actualFileDependencyException =
                await Assert.ThrowsAsync<FileDependencyException>(
                    addFileTask.AsTask);

            // then
            actualFileDependencyException.Should()
                .BeEquivalentTo(expectedFileDependencyException);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileDependencyException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFilePath = GetRandomString();
            Stream someContent = CreateRandomStream();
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
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, someContent, randomCancellationToken);

            FileDependencyException actualFileDependencyException =
                await Assert.ThrowsAsync<FileDependencyException>(
                    addFileTask.AsTask);

            // then
            actualFileDependencyException.Should()
                .BeEquivalentTo(expectedFileDependencyException);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileDependencyException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someFilePath = GetRandomString();
            Stream someContent = CreateRandomStream();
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
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, someContent, randomCancellationToken);

            FileServiceException actualFileServiceException =
                await Assert.ThrowsAsync<FileServiceException>(
                    addFileTask.AsTask);

            // then
            actualFileServiceException.Should()
                .BeEquivalentTo(expectedFileServiceException);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(someFilePath, someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedFileServiceException))),
                        Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledWhileSavingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            string someFilePath = GetRandomString();
            Stream someContent = CreateRandomStream();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.fileBrokerMock.Setup(broker =>
                broker.WriteFileAsync(someFilePath, someContent, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, someContent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addFileTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.fileBrokerMock.Verify(broker =>
                broker.WriteFileAsync(someFilePath, someContent, inputCancellationToken),
                    Times.Once);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            string someFilePath = GetRandomString();
            Stream someContent = CreateRandomStream();

            // when
            ValueTask<string> addFileTask =
                this.fileService.AddFileAsync(
                    someFilePath, someContent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addFileTask.AsTask);

            this.fileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
