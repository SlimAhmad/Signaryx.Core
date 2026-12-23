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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfDocumentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document nullDocument = null;
            Stream someContent = CreateRandomStream();

            var nullDocumentOrchestrationException =
                new NullDocumentOrchestrationException(
                    message: "Document is null.");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullDocumentOrchestrationException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    nullDocument, someContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualDocumentOrchestrationValidationException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                    Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationValidationException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();
            Stream nullContent = null;

            var nullDocumentOrchestrationContentException =
                new NullDocumentOrchestrationContentException(
                    message: "Document content is null.");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullDocumentOrchestrationContentException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, nullContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualDocumentOrchestrationValidationException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                    Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationValidationException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfDocumentIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream unseekableContent = CreateUnseekableStream();
            Document invalidDocument = CreateRandomDocument();
            invalidDocument.Id = Guid.Empty;
            invalidDocument.TenantId = Guid.Empty;

            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.Id),
                values: "Required");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.TenantId),
                values: "Required");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Stream.CanSeek),
                values: "Stream must be seekable");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentOrchestrationException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    invalidDocument, unseekableContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualDocumentOrchestrationValidationException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                    Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationValidationException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowValidationExceptionOnAddIfOriginalDocumentIsNotFoundAndLogItAsync(
            bool belongsToAnotherTenant)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            Document originalDocument = CreateRandomDocument();
            Document invalidDocument = CreateNextVersion(originalDocument);
            invalidDocument.TenantId = Guid.NewGuid();

            // Both cases answer the same, so nobody learns which documents another tenant has.
            List<Document> retrievedDocuments =
                belongsToAnotherTenant ? [originalDocument] : [];

            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.OriginalDocumentId),
                values: "Document was not found");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentOrchestrationException);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    invalidDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedDocuments);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    invalidDocument, someContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualDocumentOrchestrationValidationException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    invalidDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationValidationException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(2)]
        [InlineData(4)]
        [InlineData(int.MaxValue)]
        public async Task ShouldThrowValidationExceptionOnAddIfVersionIsNotNextAndLogItAsync(
            int invalidVersion)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream someContent = CreateRandomStream();
            Document originalDocument = CreateRandomDocument();
            Document invalidDocument = CreateNextVersion(originalDocument);
            invalidDocument.Version = invalidVersion;
            List<Document> retrievedDocuments = [originalDocument, CreateNextVersion(originalDocument)];

            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.Version),
                values: "Must be 3");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentOrchestrationException);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    invalidDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedDocuments);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    invalidDocument, someContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualDocumentOrchestrationValidationException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    invalidDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentOrchestrationValidationException))),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
