// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Api.Brokers.DateTimes;
using Signaryx.Samples.Api.Brokers.Identifiers;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Services.Foundations.Documents;
using Signaryx.Samples.Api.Services.Foundations.SigningSessions;

namespace Signaryx.Samples.Api.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationService : ISigningOrchestrationService
    {
        private const string ProviderName = "DocuSeal";
        private const int DaysToSign = 7;
        private readonly IDocumentService documentService;
        private readonly ISigningSessionService signingSessionService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly IIdentifierBroker identifierBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningOrchestrationService(
            IDocumentService documentService,
            ISigningSessionService signingSessionService,
            IDateTimeBroker dateTimeBroker,
            IIdentifierBroker identifierBroker,
            ILoggingBroker loggingBroker)
        {
            this.documentService = documentService;
            this.signingSessionService = signingSessionService;
            this.dateTimeBroker = dateTimeBroker;
            this.identifierBroker = identifierBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Signing> SubmitSigningAsync(
            SigningSubmission signingSubmission,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSubmission(signingSubmission);

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            Document document =
                await this.documentService.AddDocumentAsync(
                    await CreateDocumentAsync(signingSubmission, currentDate),
                    signingSubmission.Content,
                    cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signingSubmission, document, currentDate);

            (List<Participant> participants, List<SignatureField> signatureFields) =
                await CreateParticipantsAsync(signingSubmission.Signers, signingSession);

            await this.signingSessionService.AddSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);

            SigningSession sentSigningSession =
                await this.signingSessionService.SendSigningSessionAsync(
                    new SigningAction
                    {
                        TenantId = signingSession.TenantId,
                        SigningSessionId = signingSession.Id,
                        ActorId = signingSubmission.ActorId
                    },
                    cancellationToken);

            return MapToSigning(sentSigningSession);
        }, cancellationToken);

        public ValueTask<Signing> RetrieveSigningByIdAsync(
            Guid tenantId,
            Guid signingId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningId(tenantId, signingId);

            return MapToSigning(
                await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    tenantId, signingId, cancellationToken));
        }, cancellationToken);

        public ValueTask<Signing> RefreshSigningByIdAsync(
            Guid tenantId,
            Guid signingId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningId(tenantId, signingId);

            return MapToSigning(
                await this.signingSessionService.RefreshSigningSessionAsync(
                    tenantId, signingId, cancellationToken));
        }, cancellationToken);

        public ValueTask<SignedDocument> RetrieveSignedDocumentAsync(
            Guid tenantId,
            Guid signingId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningId(tenantId, signingId);

            Document document =
                await this.documentService.AddSignedDocumentAsync(tenantId, signingId, cancellationToken);

            Stream content =
                await this.documentService.RetrieveDocumentContentAsync(document, cancellationToken);

            return new SignedDocument
            {
                Name = document.Name,
                ContentType = document.ContentType,
                Content = content
            };
        }, cancellationToken);

        // Null when the message is about something that this application did not send.
        public ValueTask<Signing> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningWebhook(tenantId, signingWebhook);

            SigningSession signingSession =
                await this.signingSessionService.ProcessSigningWebhookAsync(
                    tenantId, signingWebhook, cancellationToken);

            return signingSession is null ? null : MapToSigning(signingSession);
        }, cancellationToken);

        private async ValueTask<Document> CreateDocumentAsync(
            SigningSubmission signingSubmission,
            DateTimeOffset currentDate)
        {
            Guid documentId = await this.identifierBroker.GetIdentifierAsync();

            return new Document
            {
                Id = documentId,
                TenantId = signingSubmission.TenantId,
                OriginalDocumentId = documentId,
                Version = 1,
                Name = signingSubmission.DocumentName,
                ContentType = "application/pdf",
                CreatedDate = currentDate
            };
        }

        private async ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSubmission signingSubmission,
            Document document,
            DateTimeOffset currentDate)
        {
            return new SigningSession
            {
                Id = await this.identifierBroker.GetIdentifierAsync(),
                TenantId = document.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                Status = SigningSessionStatus.Created,
                ExpirationDate = currentDate.AddDays(DaysToSign),
                ProviderName = ProviderName,
                CreatedBy = signingSubmission.ActorId,
                CreatedDate = currentDate,
                UpdatedDate = currentDate
            };
        }

        private async ValueTask<(List<Participant>, List<SignatureField>)> CreateParticipantsAsync(
            List<Signer> signers,
            SigningSession signingSession)
        {
            var participants = new List<Participant>();
            var signatureFields = new List<SignatureField>();

            foreach (Signer signer in signers)
            {
                var participant = new Participant
                {
                    Id = await this.identifierBroker.GetIdentifierAsync(),
                    TenantId = signingSession.TenantId,
                    SigningSessionId = signingSession.Id,
                    Name = signer.Name,
                    Email = signer.Email,
                    Role = "Signer",
                    SigningOrder = participants.Count + 1,
                    Status = ParticipantStatus.Pending,
                    CreatedDate = signingSession.CreatedDate
                };

                participants.Add(participant);

                signatureFields.Add(new SignatureField
                {
                    Id = await this.identifierBroker.GetIdentifierAsync(),
                    TenantId = signingSession.TenantId,
                    SigningSessionId = signingSession.Id,
                    ParticipantId = participant.Id,
                    PageNumber = signer.PageNumber,
                    Left = signer.Left,
                    Top = signer.Top,
                    Width = signer.Width,
                    Height = signer.Height,
                    CreatedDate = signingSession.CreatedDate
                });
            }

            return (participants, signatureFields);
        }

        private static Signing MapToSigning(SigningSession signingSession)
        {
            return new Signing
            {
                Id = signingSession.Id,
                Status = signingSession.Status,
                ExpirationDate = signingSession.ExpirationDate,
                UpdatedDate = signingSession.UpdatedDate
            };
        }
    }
}
