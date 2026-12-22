// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
        public async Task ShouldThrowValidationExceptionOnRetrieveContentIfDocumentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document nullDocument = null;

            var nullDocumentOrchestrationException =
                new NullDocumentOrchestrationException(
                    message: "Document is null.");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullDocumentOrchestrationException);

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    nullDocument, randomCancellationToken);

            DocumentOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    retrieveTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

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
        public async Task ShouldThrowValidationExceptionOnRetrieveContentIfContentChangedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document someDocument = CreateRandomDocument();
            Stream changedContent = CreateRandomStream();
            string changedHash = GetRandomString();

            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.Hash),
                values: "Does not match the stored content");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentOrchestrationException);

            this.fileServiceMock.Setup(service =>
                service.RetrieveFileAsync(someDocument.FileReference, randomCancellationToken))
                    .ReturnsAsync(changedContent);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(changedContent, randomCancellationToken))
                    .ReturnsAsync(changedHash);

            // when
            ValueTask<Stream> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    someDocument, randomCancellationToken);

            DocumentOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<DocumentOrchestrationValidationException>(
                    retrieveTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedDocumentOrchestrationValidationException);

            changedContent.CanRead.Should().BeFalse();

            this.fileServiceMock.Verify(service =>
                service.RetrieveFileAsync(someDocument.FileReference, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(changedContent, randomCancellationToken),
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
