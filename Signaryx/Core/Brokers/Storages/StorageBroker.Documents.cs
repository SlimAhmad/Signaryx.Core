// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Brokers.Storages
{
    internal partial class StorageBroker
    {
        public DbSet<Document> Documents { get; set; }

        public async ValueTask<Document> InsertDocumentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
            await InsertAsync(document, cancellationToken);

        public async ValueTask<Document> SelectDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
            await SelectAsync<Document>(
                document => document.Id == documentId, cancellationToken);

        public async ValueTask<List<Document>> SelectDocumentsByOriginalDocumentIdAsync(
            Guid originalDocumentId,
            CancellationToken cancellationToken = default) =>
            await SelectAllAsync<Document>(
                document => document.OriginalDocumentId == originalDocumentId, cancellationToken);
    }
}
