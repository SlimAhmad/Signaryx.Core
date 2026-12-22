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
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Hashes
{
    public partial class HashServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnGenerateIfIOExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            var ioException = new IOException(message: GetRandomString());
            ioException.Data.Add("ErrorCode", new List<string> { "IOError" });

            var failedHashContentException =
                new FailedHashContentException(
                    message: "Failed hash content error occurred, contact support.",
                    innerException: ioException,
                    data: ioException.Data);

            var expectedHashDependencyException =
                new HashDependencyException(
                    message: "Hash dependency error occurred, contact support.",
                    innerException: failedHashContentException);

            this.hashBrokerMock.Setup(broker =>
                broker.ComputeSha256HashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(ioException);

            // when
            ValueTask<string> generateHashTask =
                this.hashService.GenerateHashAsync(
                    someContent, randomCancellationToken);

            HashDependencyException actualHashDependencyException =
                await Assert.ThrowsAsync<HashDependencyException>(
                    generateHashTask.AsTask);

            // then
            actualHashDependencyException.Should()
                .BeEquivalentTo(expectedHashDependencyException);

            this.hashBrokerMock.Verify(broker =>
                broker.ComputeSha256HashAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedHashDependencyException))),
                        Times.Once);

            this.hashBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnGenerateIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutHashException =
                new TimeoutHashException(
                    message: "Failed hash timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedHashDependencyException =
                new HashDependencyException(
                    message: "Hash dependency error occurred, contact support.",
                    innerException: timeoutHashException);

            this.hashBrokerMock.Setup(broker =>
                broker.ComputeSha256HashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<string> generateHashTask =
                this.hashService.GenerateHashAsync(
                    someContent, randomCancellationToken);

            HashDependencyException actualHashDependencyException =
                await Assert.ThrowsAsync<HashDependencyException>(
                    generateHashTask.AsTask);

            // then
            actualHashDependencyException.Should()
                .BeEquivalentTo(expectedHashDependencyException);

            this.hashBrokerMock.Verify(broker =>
                broker.ComputeSha256HashAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedHashDependencyException))),
                        Times.Once);

            this.hashBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnGenerateIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceError" });

            var failedHashServiceException =
                new FailedHashServiceException(
                    message: "Failed hash service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedHashServiceException =
                new HashServiceException(
                    message: "Hash service error occurred, contact support.",
                    innerException: failedHashServiceException);

            this.hashBrokerMock.Setup(broker =>
                broker.ComputeSha256HashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<string> generateHashTask =
                this.hashService.GenerateHashAsync(
                    someContent, randomCancellationToken);

            HashServiceException actualHashServiceException =
                await Assert.ThrowsAsync<HashServiceException>(
                    generateHashTask.AsTask);

            // then
            actualHashServiceException.Should()
                .BeEquivalentTo(expectedHashServiceException);

            this.hashBrokerMock.Verify(broker =>
                broker.ComputeSha256HashAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedHashServiceException))),
                        Times.Once);

            this.hashBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnGenerateIfCanceledWhileHashingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Stream someContent = CreateRandomStream();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.hashBrokerMock.Setup(broker =>
                broker.ComputeSha256HashAsync(someContent, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<string> generateHashTask =
                this.hashService.GenerateHashAsync(
                    someContent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    generateHashTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.hashBrokerMock.Verify(broker =>
                broker.ComputeSha256HashAsync(someContent, inputCancellationToken),
                    Times.Once);

            this.hashBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnGenerateIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Stream someContent = CreateRandomStream();

            // when
            ValueTask<string> generateHashTask =
                this.hashService.GenerateHashAsync(
                    someContent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                generateHashTask.AsTask);

            this.hashBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
