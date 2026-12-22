// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Exceptions;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSealIfThereIsNoCertificateAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            var sealingPdfEngine = new PdfEngine();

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

            PdfEngine sealingPdfEngine = CreateSealingPdfEngine(certificate: expiredCertificate);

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
    }
}
