// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Services.Orchestrations.Signings
{
    public interface ISigningOrchestrationService
    {
        ValueTask<Signing> SubmitSigningAsync(
            SigningSubmission signingSubmission,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> RetrieveSigningByIdAsync(
            Guid tenantId,
            Guid signingId,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> RefreshSigningByIdAsync(
            Guid tenantId,
            Guid signingId,
            CancellationToken cancellationToken = default);

        ValueTask<SignedDocument> RetrieveSignedDocumentAsync(
            Guid tenantId,
            Guid signingId,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default);
    }
}
