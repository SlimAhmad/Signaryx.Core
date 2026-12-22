// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
