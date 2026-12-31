// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal interface ISigningRequestCoordinationService
    {
        ValueTask<Document> EnsureDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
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

        ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> ExpireSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);
    }
}
