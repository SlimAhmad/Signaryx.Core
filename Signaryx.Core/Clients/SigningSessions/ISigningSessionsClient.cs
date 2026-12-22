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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Clients.SigningSessions
{
    public interface ISigningSessionsClient
    {
        /// <summary>Creates a signing session for a stored document.</summary>
        ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default);

        /// <summary>Retrieves a signing session of the given tenant.</summary>
        ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>Opens a signing session for signatures.</summary>
        ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Records that a participant signed. Confirm who the participant is first. The PDF is not changed.
        /// </summary>
        ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default);

        /// <summary>Records that a participant declined, which closes the session.</summary>
        ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Cancels a signing session that is not finished.</summary>
        ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        /// <summary>Retrieves the audit trail in order, and refuses it if it was changed.</summary>
        ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
