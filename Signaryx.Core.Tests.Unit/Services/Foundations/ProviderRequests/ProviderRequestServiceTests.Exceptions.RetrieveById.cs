// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveByIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someProviderRequestId = Guid.NewGuid();
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageProviderRequestException =
                new FailedStorageProviderRequestException(
                    message: "Failed provider request storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedProviderRequestDependencyException =
                new ProviderRequestDependencyException(
                    message: "Provider request dependency error occurred, contact support.",
                    innerException: failedStorageProviderRequestException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    someProviderRequestId, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    retrieveProviderRequestByIdTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someProviderRequestId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutProviderRequestException =
                new TimeoutProviderRequestException(
                    message: "Failed provider request timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedProviderRequestDependencyException =
                new ProviderRequestDependencyException(
                    message: "Provider request dependency error occurred, contact support.",
                    innerException: timeoutProviderRequestException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    someProviderRequestId, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    retrieveProviderRequestByIdTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someProviderRequestId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedProviderRequestServiceException =
                new FailedProviderRequestServiceException(
                    message: "Failed provider request service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedProviderRequestServiceException =
                new ProviderRequestServiceException(
                    message: "Provider request service error occurred, contact support.",
                    innerException: failedProviderRequestServiceException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    someProviderRequestId, randomCancellationToken);

            ProviderRequestServiceException actualProviderRequestServiceException =
                await Assert.ThrowsAsync<ProviderRequestServiceException>(
                    retrieveProviderRequestByIdTask.AsTask);

            // then
            actualProviderRequestServiceException.Should()
                .BeEquivalentTo(expectedProviderRequestServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestServiceException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someProviderRequestId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    someProviderRequestId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveProviderRequestByIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequestId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someProviderRequestId = Guid.NewGuid();

            // when
            ValueTask<ProviderRequest> retrieveProviderRequestByIdTask =
                this.providerRequestService.RetrieveProviderRequestByIdAsync(
                    someProviderRequestId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveProviderRequestByIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
