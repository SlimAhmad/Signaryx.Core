// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Clients.SignedDocuments
{
    public interface ISignedDocumentsClient
    {
        /// <summary>
        /// Draws every signature of a completed signing session on its document and stores the result as the
        /// document's next version. Repeating the request returns the same document.
        /// </summary>
        ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
