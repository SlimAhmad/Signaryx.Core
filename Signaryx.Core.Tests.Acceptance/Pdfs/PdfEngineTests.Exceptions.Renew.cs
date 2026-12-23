// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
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
        public async Task ShouldThrowDependencyExceptionOnRenewIfThereIsNoTimestampServerAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), cancellationToken: cancellationToken);
            using var content = new MemoryStream(signedPdf);

            // when
            ValueTask<Stream> renewPdfSealTask =
                this.pdfEngine.RenewPdfSealAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(renewPdfSealTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.InnerException.Should().BeOfType<InvalidPdfSealOptionsException>()
                    .Which.Message.Should().Be("PDF engine has no timestamp server to renew with.");
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRenewIfTimestampServerIsDownAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] signedPdf = await SignPdfAsync(CreatePdf(), cancellationToken: cancellationToken);
            using var content = new MemoryStream(signedPdf);

            // Nothing listens on this port, and a PDF without its new timestamp must not be returned.
            IPdfEngine renewingPdfEngine =
                CreateSealingPdfEngine(timestampServer: new Uri("http://127.0.0.1:1/timestamps"));

            // when
            ValueTask<Stream> renewPdfSealTask =
                renewingPdfEngine.RenewPdfSealAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(renewPdfSealTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.InnerException.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRenewIfCancelledAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);
            using var content = new MemoryStream(CreatePdf());
            IPdfEngine renewingPdfEngine = CreateRenewingPdfEngine(this.certificateAuthorityBroker);

            // when
            ValueTask<Stream> renewPdfSealTask =
                renewingPdfEngine.RenewPdfSealAsync(content, cancelledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(renewPdfSealTask.AsTask);
        }
    }
}
