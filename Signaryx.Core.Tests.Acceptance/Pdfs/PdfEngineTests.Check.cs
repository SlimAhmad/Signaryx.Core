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
using SimpleSign.PAdES.Signing;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldCheckPdfSignaturesAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), cancellationToken: cancellationToken);
            using var content = new MemoryStream(signedPdf);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.FieldName.Should().NotBeNullOrWhiteSpace();
            actualPdfSignature.SignerName.Should().Be("Someone Else");
            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Valid);
            actualPdfSignature.StatusReason.Should().BeNull();
            actualPdfSignature.SignedDate.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
            actualPdfSignature.HasTrustedTimestamp.Should().BeFalse();
        }

        [Fact]
        public async Task ShouldReturnNoSignaturesOnCheckIfPdfIsNotSignedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            actualPdfSignatures.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldReturnUnconfirmedOnCheckIfCertificateIsNotTrustedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), cancellationToken: cancellationToken);
            using var content = new MemoryStream(signedPdf);
            IPdfEngine strangerPdfEngine = CreatePdfEngine();

            // when
            List<PdfSignature> actualPdfSignatures =
                await strangerPdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Unconfirmed);
            actualPdfSignature.StatusReason.Should().NotBeNullOrWhiteSpace();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldReturnInvalidOnCheckIfPdfWasChangedAsync(bool keepsSignedPart)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf =
                await SignPdfAsync(CreatePdf(), CertificationLevel.NoChanges, cancellationToken: cancellationToken);

            byte[] changedPdf = keepsSignedPart
                ? ExtendPdf(signedPdf)
                : ChangePdf(signedPdf);

            using var content = new MemoryStream(changedPdf);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Invalid);
            actualPdfSignature.StatusReason.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task ShouldNotReturnValidOnCheckIfCertificateWasRevokedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using X509Certificate2 revokedCertificate =
                this.certificateAuthorityBroker.IssueRevokedCertificate("Someone Else");

            byte[] signedPdf = await SignPdfAsync(
                CreatePdf(),
                certificate: revokedCertificate,
                cancellationToken: cancellationToken);

            using var content = new MemoryStream(signedPdf);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().NotBe(PdfSignatureStatus.Valid);
            actualPdfSignature.StatusReason.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task ShouldReturnUnconfirmedOnCheckIfCertificateExpiredAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using X509Certificate2 expiringCertificate =
                this.certificateAuthorityBroker.IssueCertificate("Someone Else", lifetime: TimeSpan.FromSeconds(3));

            byte[] signedPdf = await SignPdfAsync(
                CreatePdf(),
                certificate: expiringCertificate,
                cancellationToken: cancellationToken);

            using var content = new MemoryStream(signedPdf);
            await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken);

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            actualPdfSignatures.Should().ContainSingle()
                .Which.Status.Should().Be(PdfSignatureStatus.Unconfirmed);
        }

        [Theory]
        [InlineData(true, PdfSignatureStatus.Unconfirmed)]
        [InlineData(false, PdfSignatureStatus.Valid)]
        public async Task ShouldNotCallPrivateAddressOnCheckIfAppDidNotAllowItAsync(
            bool checksRevocation,
            PdfSignatureStatus expectedStatus)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), cancellationToken: cancellationToken);
            using var content = new MemoryStream(signedPdf);

            IPdfEngine carefulPdfEngine = CreatePdfEngine(
                checkOptions: new PdfCheckOptions
                {
                    TrustedRoots = [this.certificateAuthorityBroker.RootCertificate],
                    ChecksRevocation = checksRevocation
                });

            int requestCount = this.certificateAuthorityBroker.RequestCount;

            // when
            List<PdfSignature> actualPdfSignatures =
                await carefulPdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            actualPdfSignatures.Should().ContainSingle()
                .Which.Status.Should().Be(expectedStatus);

            this.certificateAuthorityBroker.RequestCount.Should().Be(requestCount);
        }

        [Fact]
        public async Task ShouldCheckSignatureInNestedFieldAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdfWithNestedSignature());

            // when
            List<PdfSignature> actualPdfSignatures =
                await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            // then
            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.SignerName.Should().Be("Someone Else");
            actualPdfSignature.Status.Should().NotBe(PdfSignatureStatus.Invalid);
        }
    }
}
