// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldRetrieveDocumentByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document retrievedDocument = CreateRandomDocument();
            Guid inputDocumentId = retrievedDocument.Id;
            Document expectedDocument = retrievedDocument.DeepClone();

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            Document actualDocument =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    inputDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
