// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Signaryxes;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.AspNetCore.Services.Foundations.Documents
{
    internal partial class DocumentService : IDocumentService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public DocumentService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Document> AddSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Document> AddProviderSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
