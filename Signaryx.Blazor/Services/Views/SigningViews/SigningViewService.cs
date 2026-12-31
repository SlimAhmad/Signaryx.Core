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
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.SigningViews;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.SigningViews
{
    internal partial class SigningViewService : ISigningViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningViewService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningView> RetrieveSigningViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            return await CreateSigningViewAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningView> RefreshSigningViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            SigningSession signingSession = await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            if (signingSession is { ProviderName: not null, Status: SigningSessionStatus.InProgress })
            {
                await this.signaryxBroker.RefreshProviderSigningSessionAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);
            }

            return await CreateSigningViewAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<byte[]> RetrieveDocumentContentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            (SigningSession signingSession, _, _) =
                await RetrieveSignerAsync(signingAction, cancellationToken);

            ValidateIsOpenToRead(signingSession);
            Document document = await RetrieveCurrentDocumentAsync(signingSession, cancellationToken);
            ValidateDocument(document, signingSession);

            await using Stream content =
                await this.signaryxBroker.RetrieveDocumentContentAsync(document, cancellationToken);

            using var copy = new MemoryStream();
            await content.CopyToAsync(copy, cancellationToken);

            return copy.ToArray();
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            return await this.signaryxBroker.RetrieveSigningPageAsync(
                signingAction.TenantId,
                signingAction.SigningSessionId,
                signingAction.ParticipantId.GetValueOrDefault(),
                cancellationToken);
        }, cancellationToken);

        public ValueTask<DateTimeOffset> SendCodeAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            return await this.signaryxBroker.SendSigningCodeAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningView> ConfirmCodeAsync(
            SigningAction signingAction,
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);
            ValidateCode(code);

            await this.signaryxBroker.ConfirmSigningCodeAsync(
                signingAction, code.Trim(), cancellationToken);

            return await CreateSigningViewAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningView> SignAsync(
            SigningAction signingAction,
            byte[] signatureImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);
            ValidateSignatureImage(signatureImage);

            await this.signaryxBroker.SignDocumentAsync(
                signingAction, signatureImage, cancellationToken);

            return await CreateSigningViewAsync(signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningView> DeclineAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);
            ValidateDeclineReason(signingAction.Detail);
            await this.signaryxBroker.DeclineDocumentAsync(signingAction, cancellationToken);

            return await CreateSigningViewAsync(signingAction, cancellationToken);
        }, cancellationToken);

        private async ValueTask<SigningView> CreateSigningViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            (SigningSession signingSession, Participant signer, List<Participant> participants) =
                await RetrieveSignerAsync(signingAction, cancellationToken);

            Document document = await this.signaryxBroker.RetrieveDocumentByIdAsync(
                signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            List<SignatureField> signatureFields =
                await this.signaryxBroker.RetrieveSignatureFieldsAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            return new SigningView
            {
                DocumentName = document.Name,
                SignerName = signer.Name,
                SignerEmail = signer.Email,
                ProviderName = signingSession.ProviderName,
                ExpirationDate = signingSession.ExpirationDate,
                RequiresCode = signer.RequiresCode,
                HasDocument = IsOpenToRead(signingSession),
                State = FindState(signingSession, signer, participants),
                Fields = MapToSigningFieldViews(signatureFields, signer)
            };
        }

        private async ValueTask<(SigningSession, Participant, List<Participant>)> RetrieveSignerAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession = await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            List<Participant> participants = await this.signaryxBroker.RetrieveParticipantsAsync(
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
                return await this.signaryxBroker.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);
            }

            return signingSession.ProviderName is null
                ? await this.signaryxBroker.CreateSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken)
                : await this.signaryxBroker.CreateProviderSignedDocumentAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);
        }

        private static List<SigningFieldView> MapToSigningFieldViews(
            List<SignatureField> signatureFields,
            Participant signer)
        {
            return signatureFields.Where(signatureField => signatureField.ParticipantId == signer.Id)
                .Select(signatureField => new SigningFieldView
                {
                    PageNumber = signatureField.PageNumber,
                    Left = signatureField.Left,
                    Top = signatureField.Top,
                    Width = signatureField.Width,
                    Height = signatureField.Height
                }).ToList();
        }

        // This only tells the screen what to show. Signaryx decides again when the person signs.
        private static SigningViewState FindState(
            SigningSession signingSession,
            Participant signer,
            List<Participant> participants)
        {
            return signingSession.Status switch
            {
                SigningSessionStatus.Completed => SigningViewState.Completed,
                SigningSessionStatus.Declined => SigningViewState.Declined,
                SigningSessionStatus.Expired => SigningViewState.Expired,
                SigningSessionStatus.Cancelled => SigningViewState.Cancelled,
                SigningSessionStatus.Created => SigningViewState.Waiting,
                _ when signer.Status == ParticipantStatus.Declined => SigningViewState.Declined,
                _ when signer.Status == ParticipantStatus.Signed => SigningViewState.Signed,
                _ when signingSession.ProviderName is not null => SigningViewState.SigningWithProvider,
                _ when IsWaitingForOthers(signer, participants) => SigningViewState.Waiting,
                _ when signer is { RequiresCode: true, ConfirmedDate: null } => SigningViewState.ConfirmingCode,
                _ => SigningViewState.Signing
            };
        }

        private static bool IsWaitingForOthers(Participant signer, List<Participant> participants)
        {
            return participants.Exists(participant =>
                participant.SigningOrder < signer.SigningOrder
                    && participant.Status != ParticipantStatus.Signed);
        }

        private static bool IsOpenToRead(SigningSession signingSession) =>
            signingSession.Status is SigningSessionStatus.InProgress or SigningSessionStatus.Completed;
    }
}
