// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.SignatureFields;
using Signaryx.Core.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal partial class SigningRequestCoordinationService : ISigningRequestCoordinationService
    {
        // The smallest PNG: one transparent pixel.
        private static readonly byte[] BlankImage = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

        private readonly IDocumentOrchestrationService documentOrchestrationService;
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;
        private readonly ISignatureFieldOrchestrationService signatureFieldOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public SigningRequestCoordinationService(
            IDocumentOrchestrationService documentOrchestrationService,
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            ISignatureFieldOrchestrationService signatureFieldOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.documentOrchestrationService = documentOrchestrationService;
            this.signingSessionOrchestrationService = signingSessionOrchestrationService;
            this.signatureFieldOrchestrationService = signatureFieldOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Document> EnsureDocumentAsync(
            Document document,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.documentOrchestrationService.EnsureDocumentAsync(
                document, content, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionIsNotNull(signingSession);
            ValidateParticipantsAreNotNull(participants);
            ValidateSignatureFieldsAreNotNull(signatureFields);
            ValidateSignatureFields(signingSession, participants, signatureFields);
            ValidateProviderCanSign(signingSession, participants, signatureFields);

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            // Opening the file checks its hash, so nobody is asked to sign a file that changed in storage.
            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    document, cancellationToken);

            await ValidateSignatureFieldsFitAsync(content, signatureFields, cancellationToken);

            SigningSession createdSigningSession =
                await this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    signingSession, participants, cancellationToken);

            // A repeated request must not add places to sign to a session that people already sign.
            if (createdSigningSession.Status is SigningSessionStatus.Created
                && signatureFields.Count > 0)
            {
                await this.signatureFieldOrchestrationService.EnsureSignatureFieldsAsync(
                    createdSigningSession.Id, signatureFields, cancellationToken);
            }

            return createdSigningSession;
        }, cancellationToken);

        public ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.StartSigningSessionAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            List<SignatureField> signatureFields =
                await RetrieveUnsignedSignatureFieldsAsync(signingAction, cancellationToken);

            if (signatureFields.Count == 0)
            {
                return await this.signingSessionOrchestrationService.SignDocumentAsync(
                    signingAction, cancellationToken);
            }

            ValidateSignatureImage(signatureImage);
            signatureFields.ForEach(signatureField => signatureField.Image = signatureImage);
            await ValidateSignaturesFitAsync(signingAction, signatureFields, cancellationToken);

            SigningSession signingSession =
                await this.signingSessionOrchestrationService.SignDocumentAsync(
                    signingAction, cancellationToken);

            // Saved last, so a signature is never shown for someone who was refused. Repeating the request
            // saves an image that is still missing.
            await this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                signatureFields, cancellationToken);

            return signingSession;
        }, cancellationToken);

        public ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.DeclineDocumentAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.CancelSigningSessionAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.RetrieveAuditTrailAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<SignatureField>> RetrieveSignatureFieldsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        // A trial stamp finds missing pages and files that cannot be stamped before anyone is asked to sign.
        private async ValueTask ValidateSignatureFieldsFitAsync(
            Stream content,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken)
        {
            if (signatureFields.Count == 0)
            {
                return;
            }

            List<SignatureField> blankSignatureFields =
                signatureFields.Select(CreateBlankSignatureField).ToList();

            await using Stream stampedContent =
                await this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    content, blankSignatureFields, cancellationToken);
        }

        private static SignatureField CreateBlankSignatureField(SignatureField signatureField)
        {
            return new SignatureField
            {
                Id = signatureField.Id,
                TenantId = signatureField.TenantId,
                SigningSessionId = signatureField.SigningSessionId,
                ParticipantId = signatureField.ParticipantId,
                PageNumber = signatureField.PageNumber,
                Left = signatureField.Left,
                Top = signatureField.Top,
                Width = signatureField.Width,
                Height = signatureField.Height,
                Image = BlankImage,
                SignedDate = signatureField.SignedDate,
                CreatedDate = signatureField.CreatedDate
            };
        }

        private async ValueTask<List<SignatureField>> RetrieveUnsignedSignatureFieldsAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            List<SignatureField> signatureFields =
                await this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            return signatureFields.Where(signatureField =>
                signatureField.ParticipantId == signingAction.ParticipantId
                    && signatureField.SignedDate is null)
                        .ToList();
        }

        // A trial stamp proves that the image works before the signature is recorded.
        private async ValueTask ValidateSignaturesFitAsync(
            SigningAction signingAction,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    document, cancellationToken);

            await using Stream stampedContent =
                await this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    content, signatureFields, cancellationToken);
        }

        public ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                tenantId, status, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> ExpireSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionOrchestrationService.ExpireSigningSessionAsync(
                signingAction, cancellationToken);
        }, cancellationToken);
    }
}
