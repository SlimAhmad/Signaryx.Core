// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidStreams), DisableDiscoveryEnumeration = true)]
        public async Task ShouldRenewPdfSealAsync(Stream validStream)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream inputContent = validStream;
            Stream randomStream = CreateRandomStream();
            Stream renewedContent = randomStream;
            Stream expectedContent = renewedContent;

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.RenewPdfSealAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(renewedContent);

            // when
            Stream actualContent =
                await this.pdfService.RenewPdfSealAsync(inputContent, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.RenewPdfSealAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
