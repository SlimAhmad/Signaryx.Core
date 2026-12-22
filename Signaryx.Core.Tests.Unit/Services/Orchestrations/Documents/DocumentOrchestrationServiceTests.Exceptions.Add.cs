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
                    message: "Document orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentOrchestrationService.AddDocumentAsync(
                    someDocument, someContent, randomCancellationToken);

            DocumentOrchestrationDependencyValidationException actualDocumentOrchestrationDependencyValidationException =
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
    }
}
