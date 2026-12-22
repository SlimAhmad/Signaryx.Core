// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Seals;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        [Theory]
        [InlineData(PdfSealLevel.Basic, false)]
        [InlineData(PdfSealLevel.Timestamped, true)]
        [InlineData(PdfSealLevel.LongTerm, true)]
        public async Task ShouldSealPdfAsync(PdfSealLevel level, bool expectedTimestamp)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] pdf = CreatePdf();
            using var content = new MemoryStream(pdf);
            PdfEngine sealingPdfEngine = CreateSealingPdfEngine(level);

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            sealedPdf.Position.Should().Be(0);
            content.ToArray().Should().Equal(pdf);

            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.SignerName.Should().Be("Acme");
            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Valid);
            actualPdfSignature.HasTrustedTimestamp.Should().Be(expectedTimestamp);
        }

        [Fact]
        public async Task ShouldSayWhetherPdfsCanBeSealedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            PdfEngine sealingPdfEngine = CreateSealingPdfEngine();

            // when
            bool actualAnswerWithCertificate =
                await sealingPdfEngine.CanSealPdfsAsync(cancellationToken);

            bool actualAnswerWithoutCertificate =
                await this.pdfEngine.CanSealPdfsAsync(cancellationToken);

            // then
            actualAnswerWithCertificate.Should().BeTrue();
            actualAnswerWithoutCertificate.Should().BeFalse();
        }
    }
}
