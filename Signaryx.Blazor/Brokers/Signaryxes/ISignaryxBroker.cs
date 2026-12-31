// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Brokers.Signaryxes
{
    internal interface ISignaryxBroker
    {
        ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default);

        ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default);

        ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default);

        ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default);

        ValueTask<Document> ApproveDocumentAsync(
            Approval approval,
            PdfStamp stamp,
            Guid stampedDocumentId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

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

        ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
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

        ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<DateTimeOffset> SendSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default);

        ValueTask<List<Participant>> RemindSignersAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<List<PdfSignature>> CheckDocumentSignaturesAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> SendProviderSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> RefreshProviderSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<SigningSession> CancelProviderSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default);

        ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default);

        ValueTask<Document> CreateProviderSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default);
    }
}
