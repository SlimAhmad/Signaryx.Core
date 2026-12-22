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
using Signaryx.Pdf;
using Signaryx.Pdf.Models.Exceptions;
using SimpleSign.PAdES.Signing;

namespace Signaryx.Core.Tests.Acceptance.Pdfs
{
    public partial class PdfEngineTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSealIfPdfIsLockedAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            byte[] lockedPdf =
                await SignPdfAsync(CreatePdf(), CertificationLevel.NoChanges, cancellationToken);

            using var content = new MemoryStream(lockedPdf);
            PdfEngine sealingPdfEngine = CreateSealingPdfEngine();

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(sealPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfException>()
                .Which.Message.Should().Be("PDF is locked by an earlier signature, so it can't be sealed.");
        }

        [Theory]
        [MemberData(nameof(InvalidPdfs))]
        public async Task ShouldThrowValidationExceptionOnSealIfPdfCanNotBeOpenedAsync(byte[] invalidPdf)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            using var content = new MemoryStream(invalidPdf);
            PdfEngine sealingPdfEngine = CreateSealingPdfEngine();

            // when
            ValueTask<Stream> sealPdfTask =
                sealingPdfEngine.SealPdfAsync(content, cancellationToken);

            PdfEngineValidationException actualPdfEngineValidationException =
                await Assert.ThrowsAsync<PdfEngineValidationException>(sealPdfTask.AsTask);

            // then
            actualPdfEngineValidationException.InnerException.Should().BeOfType<InvalidPdfException>()
                .Which.Message.Should()
                    .Be("PDF could not be opened. It may be damaged or password protected.");
        }
    }
}
