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
        public async Task ShouldRenewPdfSealAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputContent = new MemoryStream();
            var renewedContent = new MemoryStream();
            Stream expectedContent = renewedContent;

            this.pdfServiceMock.Setup(service =>
                service.RenewPdfSealAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(renewedContent);

            // when
            Stream actualContent =
                await this.signatureFieldOrchestrationService.RenewPdfSealAsync(
                    inputContent, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.pdfServiceMock.Verify(service =>
                service.RenewPdfSealAsync(inputContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
