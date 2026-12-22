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
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Approvals
{
    public partial class ApprovalServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveByDocumentIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageApprovalException =
                new FailedStorageApprovalException(
                    message: "Failed approval storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedApprovalDependencyException =
                new ApprovalDependencyException(
                    message: "Approval dependency error occurred, contact support.",
                    innerException: failedStorageApprovalException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<List<Approval>> retrieveApprovalsByDocumentIdTask =
                this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    someDocumentId, randomCancellationToken);

            ApprovalDependencyException actualApprovalDependencyException =
                await Assert.ThrowsAsync<ApprovalDependencyException>(
                    retrieveApprovalsByDocumentIdTask.AsTask);

            // then
            actualApprovalDependencyException.Should()
                .BeEquivalentTo(expectedApprovalDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedApprovalDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByDocumentIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutApprovalException =
                new TimeoutApprovalException(
                    message: "Failed approval timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedApprovalDependencyException =
                new ApprovalDependencyException(
                    message: "Approval dependency error occurred, contact support.",
                    innerException: timeoutApprovalException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Approval>> retrieveApprovalsByDocumentIdTask =
                this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    someDocumentId, randomCancellationToken);

            ApprovalDependencyException actualApprovalDependencyException =
                await Assert.ThrowsAsync<ApprovalDependencyException>(
                    retrieveApprovalsByDocumentIdTask.AsTask);

            // then
            actualApprovalDependencyException.Should()
                .BeEquivalentTo(expectedApprovalDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedApprovalDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByDocumentIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedApprovalServiceException =
                new FailedApprovalServiceException(
                    message: "Failed approval service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedApprovalServiceException =
                new ApprovalServiceException(
                    message: "Approval service error occurred, contact support.",
                    innerException: failedApprovalServiceException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Approval>> retrieveApprovalsByDocumentIdTask =
                this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    someDocumentId, randomCancellationToken);

            ApprovalServiceException actualApprovalServiceException =
                await Assert.ThrowsAsync<ApprovalServiceException>(
                    retrieveApprovalsByDocumentIdTask.AsTask);

            // then
            actualApprovalServiceException.Should()
                .BeEquivalentTo(expectedApprovalServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedApprovalServiceException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByDocumentIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Approval>> retrieveApprovalsByDocumentIdTask =
                this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    someDocumentId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveApprovalsByDocumentIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectApprovalsByDocumentIdAsync(someDocumentId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByDocumentIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someDocumentId = Guid.NewGuid();

            // when
            ValueTask<List<Approval>> retrieveApprovalsByDocumentIdTask =
                this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    someDocumentId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveApprovalsByDocumentIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
