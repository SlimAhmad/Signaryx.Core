// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Brokers.SigningProviders
{
    internal class SigningProviderBroker : ISigningProviderBroker
    {
        private readonly ISigningProvider signingProvider;

        public SigningProviderBroker(ISigningProvider signingProvider) =>
            this.signingProvider = signingProvider;

        public async ValueTask<string> GetProviderNameAsync(CancellationToken cancellationToken = default) =>
            this.signingProvider.Name;

        public async ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.signingProvider.SendSigningRequestAsync(signingRequest, content, cancellationToken);

        public async ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            await this.signingProvider.RetrieveSigningReportAsync(tenantId, reference, cancellationToken);

        public async ValueTask CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            await this.signingProvider.CancelSigningRequestAsync(tenantId, reference, cancellationToken);

        public async ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default) =>
            await this.signingProvider.RetrieveSignedDocumentAsync(tenantId, reference, cancellationToken);

        public async ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
            await this.signingProvider.ReadSigningWebhookAsync(tenantId, signingWebhook, cancellationToken);

        public async ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            string reference,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
            await this.signingProvider.RetrieveSigningPageAsync(
                tenantId, reference, participantId, cancellationToken);
    }
}
