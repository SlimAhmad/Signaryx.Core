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
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(someProviderRequest);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedProviderRequestException =
                new LockedProviderRequestException(
                    message: "Provider request was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedProviderRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: "Provider request dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyValidationException actualProviderRequestDependencyValidationException =
                await Assert.ThrowsAsync<ProviderRequestDependencyValidationException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedProviderRequestDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnModifyIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(someProviderRequest);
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

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnModifyIfDatabaseUpdateErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(someProviderRequest);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageProviderRequestException =
                new FailedStorageProviderRequestException(
                    message: "Failed provider request storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedProviderRequestDependencyException =
                new ProviderRequestDependencyException(
                    message: "Provider request dependency error occurred, contact support.",
                    innerException: failedStorageProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnModifyIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(someProviderRequest);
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

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnModifyIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            ProviderRequest storageProviderRequest = CreateStorageProviderRequest(someProviderRequest);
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

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(storageProviderRequest);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestServiceException actualProviderRequestServiceException =
                await Assert.ThrowsAsync<ProviderRequestServiceException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualProviderRequestServiceException.Should()
                .BeEquivalentTo(expectedProviderRequestServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateProviderRequestAsync(someProviderRequest, storageProviderRequest, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnModifyIfCanceledWhileModifyingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    modifyProviderRequestTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectProviderRequestByIdAsync(someProviderRequest.Id, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomModifiedProviderRequest(randomDateTimeOffset);

            // when
            ValueTask<ProviderRequest> modifyProviderRequestTask =
                this.providerRequestService.ModifyProviderRequestAsync(
                    someProviderRequest, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                modifyProviderRequestTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
