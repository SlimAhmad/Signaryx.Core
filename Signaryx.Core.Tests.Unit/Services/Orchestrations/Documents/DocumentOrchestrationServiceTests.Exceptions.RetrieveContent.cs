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
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveContentIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();

            var expectedDocumentOrchestrationDependencyValidationException =
                new DocumentOrchestrationDependencyValidationException(
                    message: "Document orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.fileServiceMock.Setup(service =>
                service.RetrieveFileAsync(someDocument.FileReference, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    someDocument, randomCancellationToken);

            DocumentOrchestrationDependencyValidationException
                actualDocumentOrchestrationDependencyValidationException =
                    await Assert.ThrowsAsync<DocumentOrchestrationDependencyValidationException>(
                        retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyValidationException);

            this.fileServiceMock.Verify(service =>
                service.RetrieveFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveContentIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();

            var expectedDocumentOrchestrationDependencyException =
                new DocumentOrchestrationDependencyException(
                    message: "Document orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.fileServiceMock.Setup(service =>
                service.RetrieveFileAsync(someDocument.FileReference, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    someDocument, randomCancellationToken);

            DocumentOrchestrationDependencyException actualDocumentOrchestrationDependencyException =
                await Assert.ThrowsAsync<DocumentOrchestrationDependencyException>(
                    retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyException);

            this.fileServiceMock.Verify(service =>
                service.RetrieveFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowServiceExceptionOnRetrieveContentIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();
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

            this.fileServiceMock.Setup(service =>
                service.RetrieveFileAsync(someDocument.FileReference, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    someDocument, randomCancellationToken);

            DocumentOrchestrationServiceException actualDocumentOrchestrationServiceException =
                await Assert.ThrowsAsync<DocumentOrchestrationServiceException>(
                    retrieveTask.AsTask);

            // then
            actualDocumentOrchestrationServiceException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationServiceException);

            this.fileServiceMock.Verify(service =>
                service.RetrieveFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveContentIfCanceledWhileAddingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Document someDocument = CreateRandomDocument();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.fileServiceMock.Setup(service =>
                service.RetrieveFileAsync(someDocument.FileReference, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    someDocument, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.fileServiceMock.Verify(service =>
                service.RetrieveFileAsync(someDocument.FileReference, inputCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveContentIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Document someDocument = CreateRandomDocument();

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    someDocument, canceledToken);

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
