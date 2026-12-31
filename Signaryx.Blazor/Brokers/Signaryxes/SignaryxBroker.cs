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
using Signaryx.Core.Clients;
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
    internal class SignaryxBroker : ISignaryxBroker
    {
        private readonly ISignaryxClient signaryxClient;

        public SignaryxBroker(ISignaryxClient signaryxClient) =>
            this.signaryxClient = signaryxClient;

        public async ValueTask<Document> AddDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Documents.AddDocumentAsync(
                document, content, cancellationToken);

        public async ValueTask<Document> RetrieveDocumentByIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Documents.RetrieveDocumentByIdAsync(
                documentId, cancellationToken);

        public async ValueTask<Stream> RetrieveDocumentContentAsync(
            Document document,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Documents.RetrieveDocumentContentAsync(
                document, cancellationToken);

        public async ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SignatureIdentities.AddSignatureIdentityAsync(
                signatureIdentity, cancellationToken);

        public async ValueTask<Document> ApproveDocumentAsync(
            Approval approval,
            PdfStamp stamp,
            Guid stampedDocumentId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.Approvals.ApproveDocumentAsync(
                approval, stamp, stampedDocumentId, cancellationToken);

        public async ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

        public async ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.StartSigningSessionAsync(
                signingAction, cancellationToken);

        public async ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.RetrieveParticipantsAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.RetrieveSignatureFieldsAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.RetrieveAuditTrailAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.SignDocumentAsync(
                signingAction, signatureImage, cancellationToken);

        public async ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.DeclineDocumentAsync(
                signingAction, cancellationToken);

        public async ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningSessions.CancelSigningSessionAsync(
                signingAction, cancellationToken);

        public async ValueTask<DateTimeOffset> SendSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningCodes.SendSigningCodeAsync(
                signingAction, cancellationToken);

        public async ValueTask<Participant> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningCodes.ConfirmSigningCodeAsync(
                signingAction, code, cancellationToken);

        public async ValueTask<List<Participant>> RemindSignersAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SigningReminders.RemindSignersAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SignedDocuments.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<List<PdfSignature>> CheckDocumentSignaturesAsync(
            Guid tenantId,
            Guid documentId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.SignedDocuments.CheckDocumentSignaturesAsync(
                tenantId, documentId, cancellationToken);

        public async ValueTask<SigningSession> SendProviderSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.SendSigningSessionAsync(
                signingAction, cancellationToken);

        public async ValueTask<SigningSession> RefreshProviderSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.RefreshSigningSessionAsync(
                tenantId, signingSessionId, cancellationToken);

        public async ValueTask<SigningSession> CancelProviderSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.CancelSigningSessionAsync(
                signingAction, cancellationToken);

        public async ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.RetrieveSigningPageAsync(
                tenantId, signingSessionId, participantId, cancellationToken);

        public async ValueTask<Document> CreateProviderSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
            await this.signaryxClient.ProviderSignings.CreateSignedDocumentAsync(
                tenantId, signingSessionId, cancellationToken);
    }
}
