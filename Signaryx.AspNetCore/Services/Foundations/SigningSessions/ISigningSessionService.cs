// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningSessions
{
    public interface ISigningSessionService
    {
        ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default);

        ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default);
    }
}
