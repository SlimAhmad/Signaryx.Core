// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveDocumentsByOriginalDocumentIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<Document> retrievedDocuments = [CreateRandomDocument(), CreateRandomDocument()];
            Guid inputOriginalDocumentId = Guid.NewGuid();
            List<Document> expectedDocuments = retrievedDocuments.DeepClone();

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(inputOriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocuments);

            // when
            List<Document> actualDocuments =
                await this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputOriginalDocumentId, randomCancellationToken);

            // then
            actualDocuments.Should().BeEquivalentTo(expectedDocuments);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(inputOriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
