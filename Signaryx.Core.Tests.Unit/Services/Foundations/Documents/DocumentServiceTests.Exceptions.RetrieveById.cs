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
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveByIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageDocumentException =
                new FailedStorageDocumentException(
                    message: "Failed document storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedDocumentDependencyException =
                new DocumentDependencyException(
                    message: "Document dependency error occurred, contact support.",
                    innerException: failedStorageDocumentException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<Document> retrieveDocumentByIdTask =
                this.documentService.RetrieveDocumentByIdAsync(
                    someDocumentId, randomCancellationToken);

            DocumentDependencyException actualDocumentDependencyException =
                await Assert.ThrowsAsync<DocumentDependencyException>(
                    retrieveDocumentByIdTask.AsTask);

            // then
            actualDocumentDependencyException.Should()
                .BeEquivalentTo(expectedDocumentDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedDocumentDependencyException))),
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

            Guid someDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutDocumentException =
                new TimeoutDocumentException(
                    message: "Failed document timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedDocumentDependencyException =
                new DocumentDependencyException(
                    message: "Document dependency error occurred, contact support.",
                    innerException: timeoutDocumentException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Document> retrieveDocumentByIdTask =
                this.documentService.RetrieveDocumentByIdAsync(
                    someDocumentId, randomCancellationToken);

            DocumentDependencyException actualDocumentDependencyException =
                await Assert.ThrowsAsync<DocumentDependencyException>(
                    retrieveDocumentByIdTask.AsTask);

            // then
            actualDocumentDependencyException.Should()
                .BeEquivalentTo(expectedDocumentDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentDependencyException))),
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

            Guid someDocumentId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedDocumentServiceException =
                new FailedDocumentServiceException(
                    message: "Failed document service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedDocumentServiceException =
                new DocumentServiceException(
                    message: "Document service error occurred, contact support.",
                    innerException: failedDocumentServiceException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> retrieveDocumentByIdTask =
                this.documentService.RetrieveDocumentByIdAsync(
                    someDocumentId, randomCancellationToken);

            DocumentServiceException actualDocumentServiceException =
                await Assert.ThrowsAsync<DocumentServiceException>(
                    retrieveDocumentByIdTask.AsTask);

            // then
            actualDocumentServiceException.Should()
                .BeEquivalentTo(expectedDocumentServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentServiceException))),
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
            Guid someDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Document> retrieveDocumentByIdTask =
                this.documentService.RetrieveDocumentByIdAsync(
                    someDocumentId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveDocumentByIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectDocumentByIdAsync(someDocumentId, inputCancellationToken),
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
            Guid someDocumentId = Guid.NewGuid();

            // when
            ValueTask<Document> retrieveDocumentByIdTask =
                this.documentService.RetrieveDocumentByIdAsync(
                    someDocumentId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveDocumentByIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
