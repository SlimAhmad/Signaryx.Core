// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSealIfThereIsNoCertificateAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            IPdfEngine sealingPdfEngine = CreatePdfEngine();

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(sealPdfTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.InnerException.Should().BeOfType<InvalidPdfSealOptionsException>()
                    .Which.Message.Should().Be("PDF engine has no certificate to seal with.");
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSealIfCertificateExpiredAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            using X509Certificate2 expiredCertificate =
                this.certificateAuthorityBroker.IssueExpiredCertificate("Acme");

            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine(certificate: expiredCertificate);

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(sealPdfTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.InnerException.Should().BeOfType<InvalidPdfSealOptionsException>()
                    .Which.Message.Should().Be("The certificate to seal with has expired or is not valid yet.");
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSealIfTimestampServerIsDownAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            // Nothing listens on this port, and a seal without its timestamp must not be returned.
            IPdfEngine sealingPdfEngine =
                CreateSealingPdfEngine(timestampServer: new Uri("http://127.0.0.1:1/timestamps"));

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(sealPdfTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.InnerException.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSealIfKeyIsNotTheCertificatesAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());

            using X509Certificate2 certificate =
                this.certificateAuthorityBroker.IssueCertificate("Acme");

            using X509Certificate2 otherCertificate =
                this.certificateAuthorityBroker.IssueCertificate("Someone Else");

            IPdfEngine sealingPdfEngine =
                CreateSealingPdfEngine(certificate: certificate, key: new VaultKey(otherCertificate));

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(sealPdfTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.InnerException.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSealIfCancelledAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);
            using var content = new MemoryStream(CreatePdf());
            IPdfEngine sealingPdfEngine = CreateSealingPdfEngine();

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancelledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(sealPdfTask.AsTask);
        }
    }
}
