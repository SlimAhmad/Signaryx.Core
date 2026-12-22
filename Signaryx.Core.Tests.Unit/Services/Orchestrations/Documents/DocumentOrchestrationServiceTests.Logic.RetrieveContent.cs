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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveDocumentContentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document inputDocument = CreateRandomDocument();
            Stream retrievedContent = CreateRandomStream();
            Stream expectedContent = retrievedContent;

            this.fileServiceMock.Setup(service =>
                service.RetrieveFileAsync(inputDocument.FileReference, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(retrievedContent, randomCancellationToken))
                    .Callback(() => retrievedContent.Position = retrievedContent.Length)
                    .ReturnsAsync(inputDocument.Hash);

            // when
            Stream actualContent =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    inputDocument, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);
            actualContent.Position.Should().Be(0);

            this.fileServiceMock.Verify(service =>
                service.RetrieveFileAsync(inputDocument.FileReference, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(retrievedContent, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
