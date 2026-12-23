// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;

namespace Signaryx.Core.Services.Foundations.Pdfs
{
    internal interface IPdfService
    {
        ValueTask<Stream> StampPdfAsync(
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default);

        ValueTask<bool> CanSealPdfsAsync(CancellationToken cancellationToken = default);

        ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> RenewPdfSealAsync(
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
