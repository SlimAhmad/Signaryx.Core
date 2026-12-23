// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldReturnInvalidOnCheckIfPageWasChangedAfterArchiveTimestampAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            Assert.SkipUnless(CanSealSignedPdfs, "This engine can't make an archive seal without a license key.");
            using var content = new MemoryStream(CreatePdf());
            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(PdfSealLevel.Archive);

            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            using var changedPdf = new MemoryStream(ExtendPdf(((MemoryStream)sealedPdf).ToArray()));

            // when
            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(changedPdf, cancellationToken);

            // then
            PdfSignature actualPdfSignature =
                actualPdfSignatures.Should().ContainSingle().Subject;

            actualPdfSignature.Status.Should().Be(PdfSignatureStatus.Invalid);
            actualPdfSignature.RenewBeforeDate.Should().BeNull();
        }

        // Without a genuine archive timestamp, nothing proves that the seal existed before its certificates expired.
        [Fact]
        public async Task ShouldNotRelyOnForgedArchiveTimestampOnCheckAsync()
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

            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            using var forgedPdf = new MemoryStream(BreakLastSignature(((MemoryStream)sealedPdf).ToArray()));
            await Task.Delay(lifetime, cancellationToken);

            // when
            List<PdfSignature> actualPdfSignatures =
                await offlinePdfEngine.CheckPdfSignaturesAsync(forgedPdf, cancellationToken);

            // then
            actualPdfSignatures.Should().NotContain(pdfSignature =>
                pdfSignature.Status == PdfSignatureStatus.Valid);
        }

        [Fact]
        public async Task ShouldNotTrustForgedTimestampOnCheckAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            await using Stream sealedPdf =
                await CreateSealingPdfEngine().SealPdfAsync(content, cancellationToken);

            // The timestamp is the last part of the signature, and the signature itself doesn't cover it.
            using var forgedPdf = new MemoryStream(BreakLastSignature(((MemoryStream)sealedPdf).ToArray()));

            // when
            List<PdfSignature> actualPdfSignatures =
                await CheckPdfSignaturesAsync(forgedPdf, cancellationToken);

            // then
            actualPdfSignatures.Should().ContainSingle()
                .Which.HasTrustedTimestamp.Should().BeFalse();
        }

        // Changes one digit near the end of the last signature in the file, which is the cryptographic part of it.
        private static byte[] BreakLastSignature(byte[] pdf)
        {
            byte[] brokenPdf = [.. pdf];
            int byteRange = brokenPdf.AsSpan().LastIndexOf("/ByteRange"u8);
            int before = brokenPdf.AsSpan(0, byteRange).LastIndexOf("/Contents"u8);
            int after = byteRange + brokenPdf.AsSpan(byteRange).IndexOf("/Contents"u8);
            int endOfObject = byteRange + brokenPdf.AsSpan(byteRange).IndexOf("endobj"u8);
            int contents = after > byteRange && after < endOfObject ? after : before;
            int digits = contents + brokenPdf.AsSpan(contents).IndexOf((byte)'<') + 1;

            // The value starts with its tag and its length: 30 82, and then two bytes.
            byte[] header = Convert.FromHexString(brokenPdf.AsSpan(digits, 8));
            int length = 4 + BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(2));
            int digit = digits + ((length - 20) * 2);
            brokenPdf[digit] = brokenPdf[digit] == (byte)'0' ? (byte)'1' : (byte)'0';

            return brokenPdf;
        }
    }
}
