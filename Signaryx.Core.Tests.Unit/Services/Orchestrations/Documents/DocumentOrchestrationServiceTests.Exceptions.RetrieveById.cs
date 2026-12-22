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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveByIdIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();

            var expectedDocumentOrchestrationDependencyValidationException =
                new DocumentOrchestrationDependencyValidationException(
                    message: "Document orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Document> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    someDocumentId, randomCancellationToken);

            DocumentOrchestrationDependencyValidationException
                actualDocumentOrchestrationDependencyValidationException =
                    await Assert.ThrowsAsync<DocumentOrchestrationDependencyValidationException>(
                        retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyValidationException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveByIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();

            var expectedDocumentOrchestrationDependencyException =
                new DocumentOrchestrationDependencyException(
                    message: "Document orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Document> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    someDocumentId, randomCancellationToken);

            DocumentOrchestrationDependencyException actualDocumentOrchestrationDependencyException =
                await Assert.ThrowsAsync<DocumentOrchestrationDependencyException>(
                    retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowServiceExceptionOnRetrieveByIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someDocumentId = Guid.NewGuid();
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
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    someDocumentId, randomCancellationToken);

            DocumentOrchestrationServiceException actualDocumentOrchestrationServiceException =
                await Assert.ThrowsAsync<DocumentOrchestrationServiceException>(
                    retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationServiceException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationServiceException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByIdIfCanceledWhileAddingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someDocumentId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Document> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    someDocumentId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, inputCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someDocumentId = Guid.NewGuid();

            // when
            ValueTask<Document> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    someDocumentId, canceledToken);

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
