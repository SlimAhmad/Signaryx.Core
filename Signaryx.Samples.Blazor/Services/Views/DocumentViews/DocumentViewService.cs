// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Blazor.Brokers.Signaryxes;
using Signaryx.Samples.Blazor.Models.Documents;
using Signaryx.Samples.Blazor.Models.Tenants;

namespace Signaryx.Samples.Blazor.Services.Views.DocumentViews
{
    public class DocumentViewService : IDocumentViewService
    {
        private readonly ISignaryxBroker signaryxBroker;

        public DocumentViewService(ISignaryxBroker signaryxBroker) =>
            this.signaryxBroker = signaryxBroker;

        public async ValueTask<Guid> AddSampleDocumentAsync(
            SampleDocument sampleDocument,
            CancellationToken cancellationToken = default)
        {
            var documentId = Guid.NewGuid();

            var document = new Document
            {
                Id = documentId,
                TenantId = SampleTenant.Id,
                OriginalDocumentId = documentId,
                Version = 1,
                Name = sampleDocument.Name,
                ContentType = "application/pdf",
                CreatedDate = DateTimeOffset.UtcNow
            };

            using var content = new MemoryStream(sampleDocument.Content);

            Document addedDocument =
                await this.signaryxBroker.AddDocumentAsync(document, content, cancellationToken);

            return addedDocument.Id;
        }
    }
}
