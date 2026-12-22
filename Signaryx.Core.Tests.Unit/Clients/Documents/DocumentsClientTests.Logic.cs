// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Tests.Unit.Clients.Documents
{
    public partial class DocumentsClientTests
    {
        [Fact]
        public async Task ShouldAddDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputDocument = new Document();
            Stream inputContent = new MemoryStream();
            var expectedDocument = new Document();

            this.documentOrchestrationServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken))
                        .ReturnsAsync(expectedDocument);

            // when
            Document actualDocument =
                await this.documentsClient.AddDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            // then
            actualDocument.Should().BeSameAs(expectedDocument);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveDocumentByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputDocumentId = Guid.NewGuid();
            var expectedDocument = new Document();

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(
                    inputDocumentId, randomCancellationToken))
                        .ReturnsAsync(expectedDocument);

            // when
            Document actualDocument =
                await this.documentsClient.RetrieveDocumentByIdAsync(
                    inputDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeSameAs(expectedDocument);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(
                    inputDocumentId, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveDocumentContentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputDocument = new Document();
            Stream expectedContent = new MemoryStream();

            this.documentOrchestrationServiceMock.Setup(service =>
                service.RetrieveDocumentContentAsync(
                    inputDocument, randomCancellationToken))
                        .ReturnsAsync(expectedContent);

            // when
            Stream actualContent =
                await this.documentsClient.RetrieveDocumentContentAsync(
                    inputDocument, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(
                    inputDocument, randomCancellationToken),
                        Times.Once);

            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
