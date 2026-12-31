// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal interface ISigningSessionOrchestrationService
    {
        ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> RetrieveSignerAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> ConfirmSignerAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> ExpireSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
