// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveDocumentByIdAsync()
        {
            // given
            Guid documentId = Guid.NewGuid();
            Document expectedResult = new Document();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentByIdAsync(documentId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Document actualResult =
                await this.documentService.RetrieveDocumentByIdAsync(documentId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentByIdAsync(documentId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveDocumentContentAsync()
        {
            // given
            Document document = new Document();
            Stream expectedResult = new MemoryStream();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveDocumentContentAsync(document, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Stream actualResult =
                await this.documentService.RetrieveDocumentContentAsync(document, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveDocumentContentAsync(document, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddSignedDocumentAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            Document expectedResult = new Document();

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateSignedDocumentAsync(tenantId, signingSessionId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Document actualResult =
                await this.documentService.AddSignedDocumentAsync(tenantId, signingSessionId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSignedDocumentAsync(tenantId, signingSessionId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddProviderSignedDocumentAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            Document expectedResult = new Document();

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateProviderSignedDocumentAsync(tenantId, signingSessionId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Document actualResult =
                await this.documentService.AddProviderSignedDocumentAsync(tenantId, signingSessionId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateProviderSignedDocumentAsync(tenantId, signingSessionId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
