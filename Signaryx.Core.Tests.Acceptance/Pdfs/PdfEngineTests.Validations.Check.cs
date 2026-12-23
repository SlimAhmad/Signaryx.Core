// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
        [Theory]
        [MemberData(nameof(InvalidPdfs))]
        public async Task ShouldThrowValidationExceptionOnCheckIfPdfCanNotBeOpenedAsync(byte[] invalidPdf)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(invalidPdf);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(checkPdfSignaturesTask.AsTask);

            // then
            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfException>()
                .Which.Message.Should()
                    .Be("PDF could not be opened. It may be damaged or password protected.");
        }
    }
}
