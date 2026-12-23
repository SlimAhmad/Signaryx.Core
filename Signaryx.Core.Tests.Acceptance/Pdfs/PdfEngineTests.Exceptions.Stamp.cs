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
        public async Task ShouldThrowDependencyExceptionOnStampIfEngineFailsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            var content = new MemoryStream(CreatePdf());
            await content.DisposeAsync();
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(stampPdfTask.AsTask);

            // then
            actualPdfEngineDependencyException.Message.Should()
                .Be("PDF engine dependency error occurred, contact support.");

            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.Message.Should().Be("Failed PDF engine error occurred, contact support.");
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnStampIfCancelledAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);
            using var content = new MemoryStream(CreatePdf());
            PdfStamp stamp = CreateStamp(CreateImage());

            // when
            ValueTask<Stream> stampPdfTask =
                this.pdfEngine.StampPdfAsync(content, stamp, cancelledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(stampPdfTask.AsTask);
        }
    }
}
