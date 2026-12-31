// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Services.Coordinations.SigningCompletions
{
    internal interface ISigningCompletionCoordinationService
    {
        ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<List<PdfSignature>> CheckDocumentSignaturesAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default);

        ValueTask<Document> RenewSignedDocumentAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default);
    }
}
