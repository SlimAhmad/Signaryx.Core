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
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.ProviderRequests;
using Signaryx.Core.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.ProviderSignings
{
    internal partial class ProviderSigningCoordinationService : IProviderSigningCoordinationService
    {
        private readonly IDocumentOrchestrationService documentOrchestrationService;
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;
        private readonly IProviderRequestOrchestrationService providerRequestOrchestrationService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ProviderSigningCoordinationService(
            IDocumentOrchestrationService documentOrchestrationService,
            ISigningSessionOrchestrationService signingSessionOrchestrationService,
            IProviderRequestOrchestrationService providerRequestOrchestrationService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.documentOrchestrationService = documentOrchestrationService;
            this.signingSessionOrchestrationService = signingSessionOrchestrationService;
            this.providerRequestOrchestrationService = providerRequestOrchestrationService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> SendSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            ValidateHasProvider(signingSession);

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            List<Participant> participants =
                await this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            await using Stream content =
                await this.documentOrchestrationService.RetrieveDocumentContentAsync(
                    document, cancellationToken);

            signingAction.ProviderName = signingSession.ProviderName;

            // Started first, because that checks that the session is complete and still open. Sending can be repeated.
            SigningSession startedSigningSession =
                await this.signingSessionOrchestrationService.StartSigningSessionAsync(
                    signingAction, cancellationToken);

            await this.providerRequestOrchestrationService.SendSigningRequestAsync(
                signingSession.ProviderName,
                CreateSigningRequest(signingSession, document, participants),
                content,
                cancellationToken);

            return startedSigningSession;
        }, cancellationToken);

        private static SigningRequest CreateSigningRequest(
            SigningSession signingSession,
            Document document,
            List<Participant> participants)
        {
            return new SigningRequest
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                DocumentName = document.Name,
                ExpirationDate = signingSession.ExpirationDate,
                Signers = participants.Select(CreateSigner).ToList()
            };
        }

        private static SigningRequestSigner CreateSigner(Participant participant)
        {
            return new SigningRequestSigner
            {
                ParticipantId = participant.Id,
                Name = participant.Name,
                Email = participant.Email,
                SigningOrder = participant.SigningOrder
            };
        }

        public ValueTask<SigningSession> RefreshSigningSessionAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await RefreshAsync(tenantId, signingSessionId, cancellationToken);
        }, cancellationToken);

        // Signed people come in the order in which they signed, because the session checks whose turn it is.
        private static IEnumerable<SignerReport> FindSigned(
            SigningReport signingReport,
            SigningSession signingSession)
        {
            // A declined session takes no more signatures.
            if (signingSession.Status is SigningSessionStatus.Declined)
            {
                return [];
            }

            return signingReport.Signers.Where(signerReport => signerReport.SignedDate is not null)
                .OrderBy(signerReport => signerReport.SignedDate);
        }

        private static SigningAction CreateProviderAction(SigningSession signingSession, Guid? participantId = null)
        {
            return new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participantId,
                ActorId = signingSession.ProviderName,
                ProviderName = signingSession.ProviderName
            };
        }

        public ValueTask<SigningSession> ProcessSigningWebhookAsync(
            Guid tenantId,
            SigningWebhook signingWebhook,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Guid? signingSessionId =
                await this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    tenantId, signingWebhook, cancellationToken);

            if (signingSessionId is null)
            {
                return null;
            }

            // The message only says that something changed, so Signaryx asks the vendor what is true now.
            return await RefreshAsync(tenantId, signingSessionId.Value, cancellationToken);
        }, cancellationToken);

        private async ValueTask<SigningSession> RefreshAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    tenantId, signingSessionId, cancellationToken);

            ValidateHasProvider(signingSession);
            ValidateIsSent(signingSession);

            if (signingSession.Status is SigningSessionStatus.Expired or SigningSessionStatus.Cancelled)
            {
                return signingSession;
            }

            SigningReport signingReport =
                await this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    signingSession.Id, cancellationToken);

            foreach (SignerReport signerReport in FindSigned(signingReport, signingSession))
            {
                signingSession =
                    await this.signingSessionOrchestrationService.SignDocumentAsync(
                        CreateProviderAction(signingSession, signerReport.ParticipantId), cancellationToken);
            }

            SignerReport declined =
                signingReport.Signers.Find(signerReport => signerReport.DeclinedDate is not null);

            if (declined is not null && signingSession.Status is not SigningSessionStatus.Completed)
            {
                return await this.signingSessionOrchestrationService.DeclineDocumentAsync(
                    CreateProviderAction(signingSession, declined.ParticipantId), cancellationToken);
            }

            return (signingSession.Status, signingReport.Status) switch
            {
                (SigningSessionStatus.InProgress, SigningReportStatus.Expired) =>
                    await this.signingSessionOrchestrationService.ExpireSigningSessionAsync(
                        CreateProviderAction(signingSession), cancellationToken),

                (SigningSessionStatus.InProgress, SigningReportStatus.Cancelled) =>
                    await this.signingSessionOrchestrationService.CancelSigningSessionAsync(
                        CreateProviderAction(signingSession), cancellationToken),

                _ => signingSession
            };
        }

        public ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionIsNotNull(signingAction);

            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            ValidateHasProvider(signingSession);

            // The vendor goes first: it refuses when everyone already answered.
            await this.providerRequestOrchestrationService.CancelSigningRequestAsync(
                signingSession.Id, cancellationToken);

            signingAction.ProviderName = signingSession.ProviderName;

            return await this.signingSessionOrchestrationService.CancelSigningSessionAsync(
                signingAction, cancellationToken);
        }, cancellationToken);

        public ValueTask<Document> CreateSignedDocumentAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    tenantId, signingSessionId, cancellationToken);

            ValidateCanCreateSignedDocument(signingSession);

            Document document =
                await this.documentOrchestrationService.RetrieveDocumentByIdAsync(
                    signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            List<Document> documentVersions =
                await this.documentOrchestrationService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    document.OriginalDocumentId, cancellationToken);

            // A repeated request finds the signed document. Its id is no proof, because applications choose ids too.
            Document signedDocument =
                FindNewestSignedDocument(documentVersions, signingSession.Id);

            if (signedDocument is not null)
            {
                return signedDocument;
            }

            // Stored as it came: the vendor sealed it, and any change would break that seal.
            await using Stream signedContent =
                await this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    signingSession.Id, cancellationToken);

            Document newDocument =
                await CreateNextVersionAsync(document, documentVersions, signingSessionId: signingSession.Id);

            return await this.documentOrchestrationService.AddDocumentAsync(
                newDocument, signedContent, cancellationToken);
        }, cancellationToken);

        // Renewing the seal of a signed document adds another version for the same session.
        private static Document FindNewestSignedDocument(List<Document> documentVersions, Guid signingSessionId)
        {
            return documentVersions
                .Where(documentVersion => documentVersion.SigningSessionId == signingSessionId)
                    .MaxBy(documentVersion => documentVersion.Version);
        }

        private async ValueTask<Document> CreateNextVersionAsync(
            Document document,
            List<Document> documentVersions,
            Guid signingSessionId)
        {
            return new Document
            {
                Id = signingSessionId,
                TenantId = document.TenantId,
                OriginalDocumentId = document.OriginalDocumentId,
                Version = documentVersions.Max(documentVersion => documentVersion.Version) + 1,
                Name = document.Name,
                ContentType = document.ContentType,
                SigningSessionId = signingSessionId,
                CreatedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };
        }

        public ValueTask<Uri> RetrieveSigningPageAsync(
            Guid tenantId,
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            SigningSession signingSession =
                await this.signingSessionOrchestrationService.RetrieveSigningSessionByIdAsync(
                    tenantId, signingSessionId, cancellationToken);

            ValidateIsAtProvider(signingSession);

            return await this.providerRequestOrchestrationService.RetrieveSigningPageAsync(
                signingSession.Id, participantId, cancellationToken);
        }, cancellationToken);
    }
}
