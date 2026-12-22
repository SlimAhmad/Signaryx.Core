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
        public async Task ShouldSealPdfAsync(Stream validStream)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream inputContent = validStream;
            Stream randomStream = CreateRandomStream();
            Stream sealedContent = randomStream;
            Stream expectedContent = sealedContent;

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.SealPdfAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(sealedContent);

            // when
            Stream actualContent =
                await this.pdfService.SealPdfAsync(inputContent, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.SealPdfAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
