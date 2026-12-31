// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using SimpleSign.Core.Signing;

namespace Signaryx.Pdf
{
    internal class PdfSealKeySigner : IExternalSigner
    {
        private readonly IPdfSealKey pdfSealKey;

        public PdfSealKeySigner(IPdfSealKey pdfSealKey) =>
            this.pdfSealKey = pdfSealKey;

        public async ValueTask<ReadOnlyMemory<byte>> SignAsync(
            ExternalSigningRequest request,
            CancellationToken cancellationToken = default)
        {
            return await this.pdfSealKey.SignHashAsync(
                hash: CryptographicOperations.HashData(request.HashAlgorithm, request.DataToSign.Span),
                request.HashAlgorithm,
                cancellationToken);
        }
    }
}
