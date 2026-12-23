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
using Signaryx.Abstractions.Pdfs.Exceptions.Engines;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public abstract partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRenewIfPdfHasNoSignatureAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(CreatePdf());
            IPdfEngine renewingPdfEngine = CreateRenewingPdfEngine(this.certificateAuthorityBroker);

            // when
            ValueTask<Stream> renewPdfSealTask =
                renewingPdfEngine.RenewPdfSealAsync(content, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(renewPdfSealTask.AsTask);

            // then
            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfException>()
                .Which.Message.Should().Be("PDF has no signature to renew.");
        }
    }
}
