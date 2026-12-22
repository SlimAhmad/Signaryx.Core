// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial interface IStorageBroker
    {
        ValueTask<Document> InsertDocumentAsync(
            Document document,
            CancellationToken cancellationToken = default);

        ValueTask<Document> SelectDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        ValueTask<List<Document>> SelectDocumentsByOriginalDocumentIdAsync(
            Guid originalDocumentId,
            CancellationToken cancellationToken = default);
    }
}
