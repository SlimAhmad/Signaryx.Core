// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.ProviderRequests
{
    public partial class ProviderRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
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
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfProviderRequestAlreadyExistsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
            var duplicateKeyException = new DuplicateKeyException(GetRandomString());
            duplicateKeyException.Data.Add("ErrorCode", new List<string> { "DuplicateKeyException" });

            var alreadyExistsProviderRequestException =
                new AlreadyExistsProviderRequestException(
                    message: "Provider request with the same id already exists.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            var expectedProviderRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: "Provider request dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyValidationException actualProviderRequestDependencyValidationException =
                await Assert.ThrowsAsync<ProviderRequestDependencyValidationException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyValidationException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfDatabaseUpdateErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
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
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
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
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestDependencyException actualProviderRequestDependencyException =
                await Assert.ThrowsAsync<ProviderRequestDependencyException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestDependencyException.Should()
                .BeEquivalentTo(expectedProviderRequestDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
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
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, randomCancellationToken);

            ProviderRequestServiceException actualProviderRequestServiceException =
                await Assert.ThrowsAsync<ProviderRequestServiceException>(
                    addProviderRequestTask.AsTask);

            // then
            actualProviderRequestServiceException.Should()
                .BeEquivalentTo(expectedProviderRequestServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledWhileAddingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addProviderRequestTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertProviderRequestAsync(someProviderRequest, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest someProviderRequest = CreateRandomProviderRequest(randomDateTimeOffset);

            // when
            ValueTask<ProviderRequest> addProviderRequestTask =
                this.providerRequestService.AddProviderRequestAsync(
                    someProviderRequest, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addProviderRequestTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
