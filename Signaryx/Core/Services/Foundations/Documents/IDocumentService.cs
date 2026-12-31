// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Services.Foundations.Documents
{
    internal interface IDocumentService
    {
        ValueTask<Document> AddDocumentAsync(
            Document document,
            CancellationToken cancellationToken = default);

        ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        ValueTask<List<Document>> RetrieveDocumentsByOriginalDocumentIdAsync(
            Guid originalDocumentId,
            CancellationToken cancellationToken = default);
    }
}
