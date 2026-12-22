// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.Documents
{
    public partial class DocumentsClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnAddIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someDocument = new Document();
            Stream someContent = new MemoryStream();

            var expectedException =
                new DocumentClientValidationException(
                    message: "Document client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentsClient.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentClientValidationException actualException =
                await Assert.ThrowsAsync<DocumentClientValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnAddIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someDocument = new Document();
            Stream someContent = new MemoryStream();

            var expectedException =
                new DocumentClientDependencyException(
                    message: "Document client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentsClient.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentClientDependencyException actualException =
                await Assert.ThrowsAsync<DocumentClientDependencyException>(
                    addDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someDocument = new Document();
            Stream someContent = new MemoryStream();
            var serviceException = new Exception(message: GetRandomString());

            var failedDocumentClientServiceException =
                new FailedDocumentClientServiceException(
                    message: "Failed document client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new DocumentClientServiceException(
                    message: "Document client service error occurred, contact support.",
                    innerException: failedDocumentClientServiceException);

            this.documentOrchestrationServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentsClient.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentClientServiceException actualException =
                await Assert.ThrowsAsync<DocumentClientServiceException>(
                    addDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someDocument = new Document();
            Stream someContent = new MemoryStream();
            var expectedException = new OperationCanceledException();

            this.documentOrchestrationServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    someDocument, someContent, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentsClient.AddDocumentAsync(
                    someDocument, someContent, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
