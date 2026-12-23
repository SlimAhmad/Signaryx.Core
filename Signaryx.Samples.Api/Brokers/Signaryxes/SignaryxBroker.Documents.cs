// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Samples.Api.Brokers.Signaryxes
{
    public partial class SignaryxBroker
    {
        public async ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Documents.AddDocumentAsync(
                document, content, cancellationToken);

        public async ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Documents.RetrieveDocumentContentAsync(
                document, cancellationToken);
    }
}
