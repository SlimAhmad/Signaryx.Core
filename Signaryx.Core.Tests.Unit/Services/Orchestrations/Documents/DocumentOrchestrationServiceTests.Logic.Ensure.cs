// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
        public async Task ShouldAddDocumentOnEnsureIfItDoesNotExistAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document inputDocument = CreateRandomDocument();
            Stream inputContent = CreateRandomStream();
            string generatedHash = GetRandomString();
            string addedFileReference = GetRandomString();
            Document addedDocument = CreateRandomDocument();
            Document expectedDocument = addedDocument.DeepClone();

            string expectedFilePath =
                $"{inputDocument.TenantId}/{inputDocument.Id}/{generatedHash}";

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.Id, randomCancellationToken))
                        .ReturnsAsync([]);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(generatedHash);

            this.fileServiceMock.Setup(service =>
                service.AddFileAsync(expectedFilePath, inputContent, randomCancellationToken))
                    .ReturnsAsync(addedFileReference);

            this.documentServiceMock.Setup(service =>
                service.AddDocumentAsync(inputDocument, randomCancellationToken))
                    .ReturnsAsync(addedDocument);

            // when
            Document actualDocument =
                await this.documentOrchestrationService.EnsureDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.Id, randomCancellationToken),
                        Times.Once);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.fileServiceMock.Verify(service =>
                service.AddFileAsync(expectedFilePath, inputContent, randomCancellationToken),
                    Times.Once);

            this.documentServiceMock.Verify(service =>
                service.AddDocumentAsync(inputDocument, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnExistingDocumentOnEnsureAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document existingDocument = CreateRandomDocument();
            Document nextVersion = CreateNextVersion(existingDocument);
            Document inputDocument = existingDocument.DeepClone();
            inputDocument.Hash = null;
            Document expectedDocument = existingDocument.DeepClone();
            Stream inputContent = CreateRandomStream();
            inputContent.Position = inputContent.Length;
            long actualHashPosition = -1;

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.Id, randomCancellationToken))
                        .ReturnsAsync([nextVersion, existingDocument]);

            this.hashServiceMock.Setup(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken))
                    .Callback(() => actualHashPosition = inputContent.Position)
                    .ReturnsAsync(existingDocument.Hash);

            // when
            Document actualDocument =
                await this.documentOrchestrationService.EnsureDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);
            actualHashPosition.Should().Be(0);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputDocument.Id, randomCancellationToken),
                        Times.Once);

            this.hashServiceMock.Verify(service =>
                service.GenerateHashAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.hashServiceMock.VerifyNoOtherCalls();
            this.fileServiceMock.VerifyNoOtherCalls();
            this.documentServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
