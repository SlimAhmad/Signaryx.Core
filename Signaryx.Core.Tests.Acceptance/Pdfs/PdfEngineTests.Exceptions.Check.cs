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
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnCheckIfEngineFailsAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            var content = new MemoryStream(CreatePdf());
            await content.DisposeAsync();

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            PdfEngineDependencyException actualPdfEngineDependencyException =
                await Assert.ThrowsAsync<PdfEngineDependencyException>(checkPdfSignaturesTask.AsTask);

            // then
            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCheckIfCancelledAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);
            using var content = new MemoryStream(CreatePdf());

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfEngine.CheckPdfSignaturesAsync(content, cancelledToken);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(checkPdfSignaturesTask.AsTask);
        }
    }
}
