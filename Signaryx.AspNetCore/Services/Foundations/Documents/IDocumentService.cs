// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.AspNetCore.Services.Foundations.Documents
{
    public interface IDocumentService
    {
        ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default);

        ValueTask<Document> AddSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Document> AddProviderSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
