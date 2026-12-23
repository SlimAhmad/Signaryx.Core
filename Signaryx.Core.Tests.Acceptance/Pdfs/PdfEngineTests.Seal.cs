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
using Signaryx.Pdf;
using SimpleSign.PAdES.Signing;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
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
            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(level);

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

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine();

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

            IPdfEngine sealingPdfEngine =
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

            Assert.SkipUnless(CanSealSignedPdfs, "This engine can't seal a signed PDF without a license key.");
            byte[] signedPdf = await SignPdfAsync(CreatePdf(), earlierLevel, cancellationToken: cancellationToken);
            using var content = new MemoryStream(signedPdf);
            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine();

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            actualPdfSignatures.Should().HaveCount(2)
                .And.OnlyContain(pdfSignature => pdfSignature.Status == PdfSignatureStatus.Valid);
        }

        [Fact]
        public async Task ShouldSealPdfForLongTermWithTimestampFromOtherAuthorityAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            using var otherAuthorityBroker = new CertificateAuthorityBroker();

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(
                PdfSealLevel.LongTerm,
                timestampServer: otherAuthorityBroker.TimestampServer,
                timestampRootCertificate: otherAuthorityBroker.RootCertificate);

            IPdfEngine checkingPdfEngine = CreatePdfEngine(
                checkOptions: new PdfCheckOptions
                {
                    TrustedRoots =
                    [
                        this.certificateAuthorityBroker.RootCertificate,
                        otherAuthorityBroker.RootCertificate
                    ],
                    PrivateAddresses =
                    [
                        this.certificateAuthorityBroker.Address,
                        otherAuthorityBroker.Address
                    ]
                });

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await checkingPdfEngine.CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Valid);
            actualPdfSignature.HasTrustedTimestamp.Should().BeTrue();
        }

        [Fact]
        public async Task ShouldSealPdfWithEllipticCurveKeyAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            using X509Certificate2 certificate =
                this.certificateAuthorityBroker.IssueEllipticCurveCertificate("Acme");

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(certificate: certificate);

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            actualPdfSignatures.Should().ContainSingle()
                .Which.Status.Should().Be(PdfSignatureStatus.Valid);
        }

        [Fact]
        public async Task ShouldSealPdfThatOtherLibrariesAcceptAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(PdfSealLevel.LongTerm);

            var otherPdfEngine = new PdfEngine(
                checkOptions: new PdfCheckOptions
                {
                    TrustedRoots = [this.certificateAuthorityBroker.RootCertificate],
                    PrivateAddresses = [this.certificateAuthorityBroker.Address]
                });

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await otherPdfEngine.CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Valid);
            actualPdfSignature.HasTrustedTimestamp.Should().BeTrue();
        }

        [Fact]
        public async Task ShouldKeepArchiveSealValidAfterCertificatesExpireAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            Assert.SkipUnless(CanSealSignedPdfs, "This engine can't make an archive seal without a license key.");

            using var content = new MemoryStream(CreatePdf());
            TimeSpan lifetime = TimeSpan.FromSeconds(4);

            using CertificateAuthorityBroker expiringAuthorityBroker =
                CertificateAuthorityBroker.CreateWithTimestampLifetime(lifetime);

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(
                PdfSealLevel.Archive,
                certificate: this.certificateAuthorityBroker.IssueCertificate("Acme", lifetime),
                timestampServer: expiringAuthorityBroker.TimestampServer,
                timestampRootCertificate: expiringAuthorityBroker.RootCertificate);

            IPdfEngine offlinePdfEngine =
                CreateOfflinePdfEngine(this.certificateAuthorityBroker, expiringAuthorityBroker);

            // when
            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            await Task.Delay(lifetime, cancellationToken);

            // then
            List<PdfSignature> actualPdfSignatures =
                await offlinePdfEngine.CheckPdfSignaturesAsync(sealedPdf, cancellationToken);

            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Valid);
            actualPdfSignature.HasTrustedTimestamp.Should().BeTrue();
        }
    }
}
