// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Seals;
using SimpleSign.PAdES.Signing;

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

        [Fact]
        public async Task ShouldSealPdfWithKeyKeptElsewhereAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            using X509Certificate2 certificate =
                this.certificateAuthorityBroker.IssueCertificate("Acme");

            using X509Certificate2 certificateWithoutKey =
                X509CertificateLoader.LoadCertificate(certificate.RawData);

            PdfEngine sealingPdfEngine =
                CreateSealingPdfEngine(certificate: certificateWithoutKey, key: new VaultKey(certificate));

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            actualPdfSignatures.Should().ContainSingle()
                .Which.Status.Should().Be(PdfSignatureStatus.Valid);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(CertificationLevel.FormFilling)]
        public async Task ShouldKeepEarlierSignaturesOnSealAsync(CertificationLevel? earlierLevel)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), earlierLevel, cancellationToken);
            using var content = new MemoryStream(signedPdf);
            PdfEngine sealingPdfEngine = CreateSealingPdfEngine();

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            actualPdfSignatures.Should().HaveCount(2)
                .And.OnlyContain(pdfSignature => pdfSignature.Status == PdfSignatureStatus.Valid);
        }
    }
}
