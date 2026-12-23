// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Theory]
        [InlineData(PdfSealLevel.Basic, false)]
        [InlineData(PdfSealLevel.Timestamped, false)]
        [InlineData(PdfSealLevel.LongTerm, true)]
        [InlineData(PdfSealLevel.Archive, true)]
        public async Task ShouldReturnRenewBeforeDateOnCheckAsync(PdfSealLevel level, bool outlivesCertificate)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            Assert.SkipUnless(
                CanSealSignedPdfs || level is not PdfSealLevel.Archive,
                "This engine can't make an archive seal without a license key.");

            using var content = new MemoryStream(CreatePdf());

            using X509Certificate2 certificate =
                this.certificateAuthorityBroker.IssueCertificate("Acme", lifetime: TimeSpan.FromDays(10));

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(level, certificate);

            DateTimeOffset expectedDate = outlivesCertificate
                ? this.certificateAuthorityBroker.TimestampExpiryDate
                : certificate.NotAfter;

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            // then
            actualPdfSignatures.Should().ContainSingle()
                .Which.RenewBeforeDate.Should().Be(expectedDate);
        }

        [Fact]
        public async Task ShouldReturnLaterRenewBeforeDateOnCheckIfSealWasRenewedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            Assert.SkipUnless(CanSealSignedPdfs, "This engine can't renew a seal without a license key.");

            using var content = new MemoryStream(CreatePdf());

            using CertificateAuthorityBroker laterAuthorityBroker =
                CertificateAuthorityBroker.CreateWithTimestampLifetime(TimeSpan.FromDays(25));

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(PdfSealLevel.Archive);

            IPdfEngine renewingPdfEngine =
                CreateRenewingPdfEngine(laterAuthorityBroker, this.certificateAuthorityBroker);

            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // when
            await using Stream renewedPdf =
                await renewingPdfEngine.RenewPdfSealAsync(sealedPdf, cancellationToken);

            List<PdfSignature> actualPdfSignatures =
                await renewingPdfEngine.CheckPdfSignaturesAsync(renewedPdf, cancellationToken);

            // then
            actualPdfSignatures.Should().ContainSingle()
                .Which.RenewBeforeDate.Should().Be(laterAuthorityBroker.TimestampExpiryDate);
        }

        [Fact]
        public async Task ShouldReturnNoRenewBeforeDateOnCheckIfSignatureIsNotValidAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), cancellationToken: cancellationToken);
            using var content = new MemoryStream(ChangePdf(signedPdf));

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            actualPdfSignatures.Should().ContainSingle()
                .Which.RenewBeforeDate.Should().BeNull();
        }
    }
}
