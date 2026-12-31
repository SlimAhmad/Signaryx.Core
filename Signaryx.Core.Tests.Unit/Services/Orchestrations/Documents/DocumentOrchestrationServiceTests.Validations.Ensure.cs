// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfDocumentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document nullDocument = null;
            Stream someContent = CreateRandomStream();

            var expectedException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: new NullDocumentOrchestrationException(
                        message: "Document is null."));

            // when
            ValueTask<Document> ensureDocumentTask =
                this.documentOrchestrationService.EnsureDocumentAsync(
                    nullDocument, someContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    ensureDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfExistingDocumentIsDifferentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document existingDocument = CreateRandomDocument();
            Document inputDocument = existingDocument.DeepClone();
            inputDocument.TenantId = Guid.NewGuid();
            Stream inputContent = CreateRandomStream();
            string differentHash = $"{existingDocument.Hash}{GetRandomString()}";

            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.TenantId),
                values: "Does not match the existing document");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.Hash),
                values: "Does not match the stored content");

            var expectedException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentOrchestrationException);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.Id, randomCancellationToken))
                        .ReturnsAsync([existingDocument]);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(differentHash);

            // when
            ValueTask<Document> ensureDocumentTask =
                this.documentOrchestrationService.EnsureDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            DocumentOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    ensureDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.Id, randomCancellationToken),
                        Times.Once);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
