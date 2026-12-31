// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Samples.Blazor.Brokers.Signaryxes
{
    public interface ISignaryxBroker
    {
        ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
