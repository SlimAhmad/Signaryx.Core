// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;

namespace Signaryx.Core.Services.Orchestrations.ProviderRequests
{
    internal interface IProviderRequestOrchestrationService
    {
        ValueTask<ProviderRequest> SendSigningRequestAsync(
            string providerName,
            SigningRequest signingRequest,
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<SigningReport> RetrieveSigningReportAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<ProviderRequest> CancelSigningRequestAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> RetrieveSignedDocumentAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Guid?> ReadSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default);

        ValueTask<Uri> RetrieveSigningPageAsync(
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default);
    }
}
