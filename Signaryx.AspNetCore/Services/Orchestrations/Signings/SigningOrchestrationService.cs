// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Services.Foundations.Documents;
using Signaryx.AspNetCore.Services.Foundations.SigningCodes;
using Signaryx.AspNetCore.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Orchestrations.Signings
{
    internal partial class SigningOrchestrationService : ISigningOrchestrationService
    {
        private readonly IDocumentService documentService;
        private readonly ISigningSessionService signingSessionService;
        private readonly ISigningCodeService signingCodeService;
        private readonly ILoggingBroker loggingBroker;

        public SigningOrchestrationService(
            IDocumentService documentService,
            ISigningSessionService signingSessionService,
            ISigningCodeService signingCodeService,
            ILoggingBroker loggingBroker)
        {
            this.documentService = documentService;
            this.signingSessionService = signingSessionService;
            this.signingCodeService = signingCodeService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Signing> RetrieveSigningAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            return await RetrieveSignerSigningAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningDocument> RetrieveSigningDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            (SigningSession signingSession, _, _) =
                await RetrieveSignerAsync(signingAction, cancellationToken);

            ValidateIsOpenToRead(signingSession);

            Document document =
                await RetrieveCurrentDocumentAsync(signingSession, cancellationToken);

            ValidateDocument(document, signingSession);

            return new SigningDocument
            {
                Name = document.Name,
                ContentType = document.ContentType,

                Content = await this.documentService.RetrieveDocumentContentAsync(
                    document, cancellationToken)
            };
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            return await this.signingSessionService.RetrieveSigningPageAsync(
                signingAction.TenantId,
                signingAction.SigningSessionId,
                signingAction.ParticipantId.GetValueOrDefault(),
                cancellationToken);
        }, cancellationToken);

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            return await this.signingCodeService.AddSigningCodeAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<Signing> ConfirmSigningCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            await this.signingCodeService.ConfirmSigningCodeAsync(
                signingAction, code, cancellationToken);

            return await RetrieveSignerSigningAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<Signing> SignDocumentAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            await this.signingSessionService.SignDocumentAsync(
                signingAction, signatureImage, cancellationToken);

            return await RetrieveSignerSigningAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<Signing> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            await this.signingSessionService.DeclineDocumentAsync(
                signingAction, cancellationToken);

            return await RetrieveSignerSigningAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingSessionService.ProcessSigningWebhookAsync(
                tenantId, signingWebhook, cancellationToken);
        }, cancellationToken);

        private async ValueTask<Signing> RetrieveSignerSigningAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            (SigningSession signingSession, Participant signer, List<Participant> participants) =
                await RetrieveSignerAsync(signingAction, cancellationToken);

            Document document =
                await this.documentService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            List<SignatureField> signatureFields =
                await this.signingSessionService.RetrieveSignatureFieldsAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            return new Signing
            {
                SigningSessionId = signingSession.Id,
                DocumentName = document.Name,
                DocumentContentType = document.ContentType,
                Status = signingSession.Status,
                ExpirationDate = signingSession.ExpirationDate,
                ProviderName = signingSession.ProviderName,
                SignerName = signer.Name,
                SignerStatus = signer.Status,
                IsTurn = IsTurn(signingSession, signer, participants),
                RequiresCode = signer.RequiresCode,
                ConfirmedDate = signer.ConfirmedDate,
                Fields = MapToSigningFields(signatureFields, signer)
            };
        }

        private static List<SigningField> MapToSigningFields(
            List<SignatureField> signatureFields,
            Participant signer)
        {
            return signatureFields.Where(signatureField => signatureField.ParticipantId == signer.Id)
                .Select(signatureField => new SigningField
                {
                    PageNumber = signatureField.PageNumber,
                    Left = signatureField.Left,
                    Top = signatureField.Top,
                    Width = signatureField.Width,
                    Height = signatureField.Height
                }).ToList();
        }

        private async ValueTask<(SigningSession, Participant, List<Participant>)> RetrieveSignerAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession =
                await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            List<Participant> participants =
                await this.signingSessionService.RetrieveParticipantsAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            Participant signer = participants.Find(participant =>
                participant.Id == signingAction.ParticipantId);

            ValidateSignerExists(signer);

            return (signingSession, signer, participants);
        }

        // People read what they are asked to sign, and later the signed result.
        private async ValueTask<Document> RetrieveCurrentDocumentAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            if (signingSession.Status != SigningSessionStatus.Completed)
            {
                return await this.documentService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);
            }

            return signingSession.ProviderName is null
                ? await this.documentService.AddSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken)
                : await this.documentService.AddProviderSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);
        }

        // This only tells the screen what to show. Signaryx decides again when the person signs.
        private static bool IsTurn(
            SigningSession signingSession,
            Participant signer,
            List<Participant> participants)
        {
            return signingSession.Status == SigningSessionStatus.InProgress
                && signingSession.ProviderName is null
                && signer.Status == ParticipantStatus.Pending
                && participants.Exists(participant =>
                    participant.SigningOrder < signer.SigningOrder
                        && participant.Status != ParticipantStatus.Signed) is false;
        }
    }
}
