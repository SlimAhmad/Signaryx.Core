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

namespace Signaryx.Core.Clients.SignedDocuments
{
    public interface ISignedDocumentsClient
    {
        /// <summary>
        /// Draws every signature of a completed signing session on its document, seals the PDF if the PDF engine has a
        /// certificate, and stores the result as the document's next version. Repeating the request returns the same
        /// document. Without signature fields and a certificate, the original document is returned.
        /// </summary>
        ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lists the certificate signatures in a stored PDF and says whether each one is valid. The list is empty
        /// if the PDF has none.
        /// </summary>
        ValueTask<List<PdfSignature>> CheckDocumentSignaturesAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default);
    }
}
