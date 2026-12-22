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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByOriginalIdIfOriginalIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidOriginalDocumentId = Guid.Empty;

            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentOrchestrationException.AddData(
                key: nameof(Document.OriginalDocumentId),
                values: "Required");

            var expectedDocumentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentOrchestrationException);

            // when
            ValueTask<List<Document>> retrieveTask =
                this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    invalidOriginalDocumentId, randomCancellationToken);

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
    }
}
