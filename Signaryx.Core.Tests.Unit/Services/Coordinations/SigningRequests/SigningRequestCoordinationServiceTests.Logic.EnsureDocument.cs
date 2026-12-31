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

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldEnsureDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputDocument = new Document();
            var ensuredDocument = new Document();
            using var inputContent = new MemoryStream();

            this.documentOrchestrationServiceMock.Setup(service =>
                service.EnsureDocumentAsync(inputDocument, inputContent, randomCancellationToken))
                    .ReturnsAsync(ensuredDocument);

            // when
            Document actualDocument =
                await this.signingRequestCoordinationService.EnsureDocumentAsync(
                    inputDocument, inputContent, randomCancellationToken);

            // then
            actualDocument.Should().BeSameAs(ensuredDocument);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(inputDocument, inputContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
