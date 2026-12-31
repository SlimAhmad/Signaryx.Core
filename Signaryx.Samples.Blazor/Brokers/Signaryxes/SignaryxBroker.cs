// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Samples.Blazor.Brokers.Signaryxes
{
    public class SignaryxBroker : ISignaryxBroker
    {
        private readonly ISignaryxClient signaryxClient;

        public SignaryxBroker(ISignaryxClient signaryxClient) =>
            this.signaryxClient = signaryxClient;

        public async ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Documents.AddDocumentAsync(document, content, cancellationToken);
    }
}
