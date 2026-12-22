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
    }
}
