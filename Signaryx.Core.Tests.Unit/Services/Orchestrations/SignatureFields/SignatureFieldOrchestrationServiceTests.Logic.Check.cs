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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldCheckPdfSignaturesAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputContent = new MemoryStream();
            List<PdfSignature> foundPdfSignatures = [new PdfSignature { FieldName = GetRandomString() }];
            List<PdfSignature> expectedPdfSignatures = foundPdfSignatures.DeepClone();

            this.pdfServiceMock.Setup(service =>
                service.CheckPdfSignaturesAsync(inputContent, randomCancellationToken))
                    .ReturnsAsync(foundPdfSignatures);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(
                    inputContent, randomCancellationToken);

            // then
            actualPdfSignatures.Should().BeEquivalentTo(expectedPdfSignatures);

            this.pdfServiceMock.Verify(service =>
                service.CheckPdfSignaturesAsync(inputContent, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
