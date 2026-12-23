// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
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
        public async Task ShouldAddDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document randomDocument = CreateRandomDocument();
            Document inputDocument = randomDocument;
            Stream inputContent = CreateRandomStream();
            string generatedHash = GetRandomString();
            string addedFileReference = GetRandomString();

            string expectedFilePath =
                $"{inputDocument.TenantId}/{inputDocument.Id}/{generatedHash}";

            Document expectedInputDocument = inputDocument.DeepClone();
            expectedInputDocument.FileReference = addedFileReference;
            expectedInputDocument.Hash = generatedHash;
            expectedInputDocument.Size = inputContent.Length;
            Document addedDocument = expectedInputDocument.DeepClone();
            Document expectedDocument = addedDocument.DeepClone();
            long actualFilePosition = -1;

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken))
                    .Callback(() => inputContent.Position = inputContent.Length)
                    .ReturnsAsync(generatedHash);

            this.fileServiceMock.Setup(service =>
                service.AddFileAsync(expectedFilePath, inputContent, randomCancellationToken))
                    .Callback(() => actualFilePosition = inputContent.Position)
                    .ReturnsAsync(addedFileReference);

            this.documentServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(expectedInputDocument)),
                    randomCancellationToken))
                        .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.documentOrchestrationService.AddDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            actualFilePosition.Should().Be(0);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.fileServiceMock.Verify(service =>
                service.AddFileAsync(expectedFilePath, inputContent, randomCancellationToken),
                    Times.Once);

            this.documentServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(expectedInputDocument)),
                    randomCancellationToken),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddNextVersionOfDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document originalDocument = CreateRandomDocument();
            Document latestDocument = CreateNextVersion(originalDocument);
            List<Document> retrievedDocuments = [latestDocument, originalDocument];
            Document inputDocument = CreateNextVersion(latestDocument);
            Stream inputContent = CreateRandomStream();
            string generatedHash = GetRandomString();
            string addedFileReference = GetRandomString();

            string expectedFilePath =
                $"{inputDocument.TenantId}/{inputDocument.Id}/{generatedHash}";

            Document expectedInputDocument = inputDocument.DeepClone();
            expectedInputDocument.FileReference = addedFileReference;
            expectedInputDocument.Hash = generatedHash;
            expectedInputDocument.Size = inputContent.Length;
            Document addedDocument = expectedInputDocument.DeepClone();
            Document expectedDocument = addedDocument.DeepClone();
            long actualFilePosition = -1;

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.OriginalDocumentId, randomCancellationToken))
                        .ReturnsAsync(retrievedDocuments);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken))
                    .Callback(() => inputContent.Position = inputContent.Length)
                    .ReturnsAsync(generatedHash);

            this.fileServiceMock.Setup(service =>
                service.AddFileAsync(expectedFilePath, inputContent, randomCancellationToken))
                    .Callback(() => actualFilePosition = inputContent.Position)
                    .ReturnsAsync(addedFileReference);

            this.documentServiceMock.Setup(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(expectedInputDocument)),
                    randomCancellationToken))
                        .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.documentOrchestrationService.AddDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            actualFilePosition.Should().Be(0);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.OriginalDocumentId, randomCancellationToken),
                        Times.Once);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.fileServiceMock.Verify(service =>
                service.AddFileAsync(expectedFilePath, inputContent, randomCancellationToken),
                    Times.Once);

            this.documentServiceMock.Verify(service =>
                service.AddDocumentAsync(
                    It.Is(SameDocumentAs(expectedInputDocument)),
                    randomCancellationToken),
                        Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
