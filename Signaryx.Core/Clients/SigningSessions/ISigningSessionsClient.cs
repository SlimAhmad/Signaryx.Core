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
        /// <summary>
        /// Creates a signing session for a stored document. Each signature field is a place where a participant's
        /// signature is drawn. Participants without one can sign too.
        /// </summary>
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
        /// Records that a participant signed. Confirm who the participant is first. The image, a PNG or JPEG of up
        /// to 1 MB, is required if the participant has signature fields.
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

        /// <summary>Retrieves the participants of a signing session, and what each of them did.</summary>
        ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the places on the document where the participants sign, with the signatures given so far.
        /// </summary>
        ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all signing sessions of a tenant that have this status. Use it to find the open sessions to
        /// remind or expire.
        /// </summary>
        ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Closes an unfinished signing session whose expiration date has passed, and records it in the audit trail.
        /// </summary>
        ValueTask<SigningSession> ExpireSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);
    }
}
