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
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfDependencyValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();
            Stream someContent = CreateRandomStream();

            var expectedDocumentOrchestrationDependencyValidationException =
                new DocumentOrchestrationDependencyValidationException(
                    message: "Document orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentOrchestrationDependencyValidationException
                actualDocumentOrchestrationDependencyValidationException =
                    await Assert.ThrowsAsync<DocumentOrchestrationDependencyValidationException>(
                        addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyValidationException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();
            Stream someContent = CreateRandomStream();

            var expectedDocumentOrchestrationDependencyException =
                new DocumentOrchestrationDependencyException(
                    message: "Document orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentOrchestrationDependencyException actualDocumentOrchestrationDependencyException =
                await Assert.ThrowsAsync<DocumentOrchestrationDependencyException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationDependencyException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationDependencyException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();
            Stream someContent = CreateRandomStream();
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

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentOrchestrationServiceException actualDocumentOrchestrationServiceException =
                await Assert.ThrowsAsync<DocumentOrchestrationServiceException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationServiceException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationServiceException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledWhileAddingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Document someDocument = CreateRandomDocument();
            Stream someContent = CreateRandomStream();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(someContent, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, someContent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(someContent, inputCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Document someDocument = CreateRandomDocument();
            Stream someContent = CreateRandomStream();

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, someContent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addDocumentTask.AsTask);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
