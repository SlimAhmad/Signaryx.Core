// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldSealPdfAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputContent = new MemoryStream();
            var sealedContent = new MemoryStream();
            Stream expectedContent = sealedContent;

            this.pdfServiceMock.Setup(service =>
                service.SealPdfAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(sealedContent);

            // when
            Stream actualContent =
                await this.signatureFieldOrchestrationService.SealPdfAsync(
                    inputContent, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.pdfServiceMock.Verify(service =>
                service.SealPdfAsync(inputContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
