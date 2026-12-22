// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Pdf.Models.Exceptions;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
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
            actualPdfEngineDependencyException.Message.Should().Be("PDF engine dependency error occurred, contact support.");

            actualPdfEngineDependencyException.InnerException.Should().BeOfType<FailedPdfEngineException>()
                .Which.Message.Should().Be("Failed PDF engine error occurred, contact support.");
        }
    }
}
