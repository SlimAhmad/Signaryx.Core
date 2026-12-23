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
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Theory]
        [InlineData(PdfSealLevel.Basic)]
        [InlineData(PdfSealLevel.Timestamped)]
        [InlineData(PdfSealLevel.LongTerm)]
        [InlineData(PdfSealLevel.Archive)]
        public async Task ShouldRenewPdfSealAsync(PdfSealLevel level)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            Assert.SkipUnless(CanSealSignedPdfs, "This engine can't renew a seal without a license key.");

            using var content = new MemoryStream(CreatePdf());
            TimeSpan lifetime = TimeSpan.FromSeconds(6);

            using CertificateAuthorityBroker expiringAuthorityBroker =
                CertificateAuthorityBroker.CreateWithTimestampLifetime(lifetime);

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(
                level,
                certificate: this.certificateAuthorityBroker.IssueCertificate("Acme", lifetime),
                timestampServer: expiringAuthorityBroker.TimestampServer,
                timestampRootCertificate: expiringAuthorityBroker.RootCertificate);

            IPdfEngine renewingPdfEngine =
                CreateRenewingPdfEngine(this.certificateAuthorityBroker, expiringAuthorityBroker);

            IPdfEngine offlinePdfEngine =
                CreateOfflinePdfEngine(this.certificateAuthorityBroker, expiringAuthorityBroker);

            await using Stream sealedPdf =
                await sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            byte[] sealedBytes = ((MemoryStream)sealedPdf).ToArray();

            // when
            await using Stream renewedPdf =
                await renewingPdfEngine.RenewPdfSealAsync(sealedPdf, cancellationToken);

            await Task.Delay(lifetime, cancellationToken);

            // then
            renewedPdf.Position.Should().Be(0);
            ((MemoryStream)sealedPdf).ToArray().Should().Equal(sealedBytes);

            ((MemoryStream)renewedPdf).ToArray().AsSpan().StartsWith(sealedBytes)
                .Should().BeTrue();

            List<PdfSignature> actualPdfSignatures =
                await offlinePdfEngine.CheckPdfSignaturesAsync(renewedPdf, cancellationToken);

            actualPdfSignatures.Should().ContainSingle()
                .Which.Status.Should().Be(PdfSignatureStatus.Valid);
        }
    }
}
