// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidStreams), DisableDiscoveryEnumeration = true)]
        public async Task ShouldStampPdfAsync(Stream validStream)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream inputContent = validStream;
            PdfStamp randomStamp = CreateRandomStamp();
            PdfStamp inputStamp = randomStamp;
            Stream randomStream = CreateRandomStream();
            Stream stampedContent = randomStream;
            Stream expectedContent = stampedContent;

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.StampPdfAsync(inputContent, inputStamp, randomCancellationToken))
                    .ReturnsAsync(stampedContent);

            // when
            Stream actualContent =
                await this.pdfService.StampPdfAsync(
                    inputContent, inputStamp, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.StampPdfAsync(inputContent, inputStamp, randomCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
