// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Pdf;
using SimpleSign.PAdES.Signing;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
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
            var strangerPdfEngine = new PdfEngine();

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
                await SignPdfAsync(CreatePdf(), CertificationLevel.NoChanges, cancellationToken);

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
    }
}
