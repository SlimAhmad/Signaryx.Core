// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Tests.Unit.Clients.SignedDocuments
{
    public partial class SignedDocumentsClientTests
    {
        [Fact]
        public async Task ShouldCreateSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedDocument = new Document();

            this.signingCompletionCoordinationServiceMock.Setup(service =>
                service.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedDocument);

            // when
            Document actualDocument =
                await this.signedDocumentsClient.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualDocument.Should().BeSameAs(expectedDocument);

            this.signingCompletionCoordinationServiceMock.Verify(service =>
                service.CreateSignedDocumentAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.signingCompletionCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
