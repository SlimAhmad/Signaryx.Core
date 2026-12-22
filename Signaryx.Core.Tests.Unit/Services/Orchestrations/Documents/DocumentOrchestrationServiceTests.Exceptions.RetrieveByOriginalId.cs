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
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveByOriginalIdIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someOriginalDocumentId = Guid.NewGuid();

            var expectedDocumentOrchestrationDependencyValidationException =
                new DocumentOrchestrationDependencyValidationException(
                    message: "Document orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(someOriginalDocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Document>> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    someOriginalDocumentId, randomCancellationToken);

            DocumentOrchestrationDependencyValidationException
                actualDocumentOrchestrationDependencyValidationException =
                    await Assert.ThrowsAsync<DocumentOrchestrationDependencyValidationException>(
                        retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyValidationException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationDependencyValidationException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByOriginalIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someOriginalDocumentId = Guid.NewGuid();

            var expectedDocumentOrchestrationDependencyException =
                new DocumentOrchestrationDependencyException(
                    message: "Document orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(someOriginalDocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Document>> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    someOriginalDocumentId, randomCancellationToken);

            DocumentOrchestrationDependencyException actualDocumentOrchestrationDependencyException =
                await Assert.ThrowsAsync<DocumentOrchestrationDependencyException>(
                    retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationDependencyException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByOriginalIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someOriginalDocumentId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceError" });

            var failedDocumentOrchestrationServiceException =
                new FailedDocumentOrchestrationServiceException(
                    message: "Failed document orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedDocumentOrchestrationServiceException =
                new DocumentOrchestrationServiceException(
                    message: "Document orchestration service error occurred, contact support.",
                    innerException: failedDocumentOrchestrationServiceException);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(someOriginalDocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Document>> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    someOriginalDocumentId, randomCancellationToken);

            DocumentOrchestrationServiceException actualDocumentOrchestrationServiceException =
                await Assert.ThrowsAsync<DocumentOrchestrationServiceException>(
                    retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationServiceException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationServiceException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationServiceException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByOriginalIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someOriginalDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(someOriginalDocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Document>> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    someOriginalDocumentId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(someOriginalDocumentId, inputCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByOriginalIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someOriginalDocumentId = Guid.NewGuid();

            // when
            ValueTask<List<Document>> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    someOriginalDocumentId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveTask.AsTask);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
