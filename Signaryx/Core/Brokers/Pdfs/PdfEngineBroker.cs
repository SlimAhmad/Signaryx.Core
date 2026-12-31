// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Core.Brokers.Pdfs
{
    internal class PdfEngineBroker : IPdfEngineBroker
    {
        private readonly IPdfEngine pdfEngine;

        public PdfEngineBroker(IPdfEngine pdfEngine) =>
            this.pdfEngine = pdfEngine;

        public async ValueTask<Stream> StampPdfAsync(
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default) =>
            await this.pdfEngine.StampPdfAsync(content, stamp, cancellationToken);

        public async ValueTask<bool> CanSealPdfsAsync(CancellationToken cancellationToken = default) =>
            await this.pdfEngine.CanSealPdfsAsync(cancellationToken);

        public async ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.pdfEngine.SealPdfAsync(content, cancellationToken);

        public async ValueTask<Stream> RenewPdfSealAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.pdfEngine.RenewPdfSealAsync(content, cancellationToken);

        public async ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.pdfEngine.CheckPdfSignaturesAsync(content, cancellationToken);
    }
}
