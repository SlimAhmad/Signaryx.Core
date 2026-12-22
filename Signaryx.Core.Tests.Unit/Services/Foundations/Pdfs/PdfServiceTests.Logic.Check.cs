// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidStreams), DisableDiscoveryEnumeration = true)]
        public async Task ShouldCheckPdfSignaturesAsync(Stream validStream)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Stream inputContent = validStream;
            List<PdfSignature> randomPdfSignatures = CreateRandomPdfSignatures();
            List<PdfSignature> foundPdfSignatures = randomPdfSignatures;
            List<PdfSignature> expectedPdfSignatures = foundPdfSignatures.DeepClone();

            this.pdfEngineBrokerMock.Setup(broker =>
                broker.CheckPdfSignaturesAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(foundPdfSignatures);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfService.CheckPdfSignaturesAsync(inputContent, randomCancellationToken);

            // then
            actualPdfSignatures.Should().BeEquivalentTo(expectedPdfSignatures);

            this.pdfEngineBrokerMock.Verify(broker =>
                broker.CheckPdfSignaturesAsync(inputContent, randomCancellationToken),
                    Times.Once);

            this.pdfEngineBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
