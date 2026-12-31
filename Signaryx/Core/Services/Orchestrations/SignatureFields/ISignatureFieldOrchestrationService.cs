// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal interface ISignatureFieldOrchestrationService
    {
        ValueTask<Stream> StampSignatureFieldsAsync(
            Stream content,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default);

        ValueTask<List<SignatureField>> EnsureSignatureFieldsAsync(
            Guid signingSessionId,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default);

        ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<List<SignatureField>> SignSignatureFieldsAsync(
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default);

        ValueTask<bool> CanSealPdfsAsync(
            CancellationToken cancellationToken = default);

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
