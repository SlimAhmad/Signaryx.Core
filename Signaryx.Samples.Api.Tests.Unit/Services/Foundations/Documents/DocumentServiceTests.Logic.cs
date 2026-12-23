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

namespace Signaryx.Samples.Api.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        [Fact]
        public async Task ShouldAddDocumentAsync()
        {
            // given
            var document = new Document();
            var content = new MemoryStream();
            Document expectedResult = new Document();

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(document, content, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Document actualResult =
                await this.documentService.AddDocumentAsync(document, content, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddDocumentAsync(document, content, TestToken),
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
        public async Task ShouldRetrieveDocumentContentAsync()
        {
            // given
            var document = new Document();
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
    }
}
