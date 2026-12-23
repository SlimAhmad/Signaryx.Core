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
    internal interface ISigningProviderBroker
    {
        ValueTask<string> GetProviderNameAsync(CancellationToken cancellationToken = default);

        ValueTask<string> SendSigningRequestAsync(
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default);

        ValueTask CancelSigningRequestAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid tenantId,
            string reference,
            CancellationToken cancellationToken = default);

        ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default);
    }
}
