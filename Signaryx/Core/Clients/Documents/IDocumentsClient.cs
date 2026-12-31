// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Clients.Documents
{
    public interface IDocumentsClient
    {
        /// <summary>Stores a document and its file. The version, hash and file never change afterwards.</summary>
        ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default);

        /// <summary>Retrieves a document of any tenant. Check its TenantId before showing it to a user.</summary>
        ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens the file of a stored document and refuses it if it changed in storage. Dispose the stream
        /// after use.
        /// </summary>
        ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default);
    }
}
