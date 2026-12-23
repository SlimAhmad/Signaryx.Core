// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Processings.AuditEvents;
using Signaryx.Core.Services.Processings.Participants;
using Signaryx.Core.Services.Processings.SigningSessions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService : ISigningSessionOrchestrationService
    {
        private readonly ISigningSessionProcessingService signingSessionProcessingService;
        private readonly IParticipantProcessingService participantProcessingService;
        private readonly IAuditEventProcessingService auditEventProcessingService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningSessionOrchestrationService(
            ISigningSessionProcessingService signingSessionProcessingService,
            IParticipantProcessingService participantProcessingService,
            IAuditEventProcessingService auditEventProcessingService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionProcessingService = signingSessionProcessingService;
            this.participantProcessingService = participantProcessingService;
            this.auditEventProcessingService = auditEventProcessingService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> CreateSigningSessionAsync(
            SigningSession signingSession,
            List<Participant> participants,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionIsNotNull(signingSession);
            ValidateParticipantsAreNotNull(participants);
            ValidateParticipants(signingSession, participants);

            SigningSession ensuredSigningSession =
                await this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    signingSession, cancellationToken);

            List<AuditEvent> auditTrail =
                await this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    ensuredSigningSession.Id, cancellationToken);

            if (IsCreationComplete(auditTrail))
            {
                return ensuredSigningSession;
            }

            await this.participantProcessingService.EnsureParticipantsAsync(
                ensuredSigningSession.Id, participants, cancellationToken);

            // Recorded last: a session without this event was not created completely and cannot start.
            await this.auditEventProcessingService.RecordAuditEventAsync(
                new AuditEvent
                {
                    TenantId = ensuredSigningSession.TenantId,
                    SigningSessionId = ensuredSigningSession.Id,
                    Type = AuditEventType.SessionCreated,
                    ActorId = ensuredSigningSession.CreatedBy,
                    DocumentHash = ensuredSigningSession.DocumentHash
                },
                cancellationToken);

            return ensuredSigningSession;
        }, cancellationToken);

        private static bool IsCreationComplete(List<AuditEvent> auditTrail) =>
            auditTrail.Any(auditEvent => auditEvent.Type == AuditEventType.SessionCreated);

        public ValueTask<SigningSession> CancelSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningAction(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            signingSession =
                await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    signingSession.Id, SigningSessionStatus.Cancelled, cancellationToken);

            await RecordAsync(
                signingSession, signingAction, AuditEventType.SessionCancelled, participantId: null, cancellationToken);

            return signingSession;
        }, cancellationToken);

        private async ValueTask<SigningSession> RetrieveSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            SigningSession signingSession =
                await this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    signingAction.SigningSessionId, cancellationToken);

            ValidateTenant(signingAction.TenantId, signingSession);
            ValidateProvider(signingAction.ProviderName, signingSession);

            return signingSession;
        }

        private async ValueTask RecordAsync(
            SigningSession signingSession,
            SigningAction signingAction,
            AuditEventType type,
            Guid? participantId,
            CancellationToken cancellationToken)
        {
            await this.auditEventProcessingService.RecordAuditEventAsync(
                new AuditEvent
                {
                    TenantId = signingSession.TenantId,
                    SigningSessionId = signingSession.Id,
                    ParticipantId = participantId,
                    Type = type,
                    ActorId = signingAction.ActorId,
                    Detail = signingAction.Detail,
                    IpAddress = signingAction.IpAddress,
                    UserAgent = signingAction.UserAgent,
                    DocumentHash = signingSession.DocumentHash
                },
                cancellationToken);
        }

        public ValueTask<SigningSession> StartSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningAction(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            await ValidateIsNotExpiredAsync(signingSession);

            List<AuditEvent> auditTrail =
                await this.auditEventProcessingService.RetrieveAuditTrailAsync(
                    signingSession.Id, cancellationToken);

            ValidateCreationIsComplete(auditTrail);

            signingSession =
                await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    signingSession.Id, SigningSessionStatus.InProgress, cancellationToken);

            await RecordAsync(
                signingSession, signingAction, AuditEventType.SessionStarted, participantId: null, cancellationToken);

            return signingSession;
        }, cancellationToken);

        public ValueTask<SigningSession> SignDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionWithParticipant(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            ValidateIsInProgress(signingSession, SigningSessionStatus.Completed);

            await ValidateCanAnswerAsync(signingSession);

            await this.participantProcessingService.CompleteParticipantAsync(
                signingSession.Id,
                signingAction.ParticipantId.Value,
                ParticipantStatus.Signed,
                cancellationToken);

            await RecordAsync(
                signingSession,
                signingAction,
                AuditEventType.ParticipantSigned,
                signingAction.ParticipantId,
                cancellationToken);

            bool haveAllSigned =
                await this.participantProcessingService.HaveAllParticipantsSignedAsync(
                    signingSession.Id, cancellationToken);

            if (haveAllSigned is false)
            {
                return signingSession;
            }

            signingSession =
                await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    signingSession.Id, SigningSessionStatus.Completed, cancellationToken);

            await RecordAsync(
                signingSession, signingAction, AuditEventType.SessionCompleted, participantId: null, cancellationToken);

            return signingSession;
        }, cancellationToken);

        public ValueTask<SigningSession> DeclineDocumentAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionWithParticipant(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            ValidateIsInProgress(signingSession, SigningSessionStatus.Declined);

            await ValidateCanAnswerAsync(signingSession);

            await this.participantProcessingService.CompleteParticipantAsync(
                signingSession.Id,
                signingAction.ParticipantId.Value,
                ParticipantStatus.Declined,
                cancellationToken);

            await RecordAsync(
                signingSession,
                signingAction,
                AuditEventType.ParticipantDeclined,
                signingAction.ParticipantId,
                cancellationToken);

            return await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                signingSession.Id, SigningSessionStatus.Declined, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<AuditEvent>> RetrieveAuditTrailAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIds(tenantId, signingSessionId);

            SigningSession signingSession =
                await this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    signingSessionId, cancellationToken);

            ValidateTenant(tenantId, signingSession);

            return await this.auditEventProcessingService.RetrieveAuditTrailAsync(
                signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> RetrieveSigningSessionByIdAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIds(tenantId, signingSessionId);

            SigningSession signingSession =
                await this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    signingSessionId, cancellationToken);

            ValidateTenant(tenantId, signingSession);

            return signingSession;
        }, cancellationToken);

        public ValueTask<Participant> RetrieveSignerAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionWithParticipant(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            ValidateIsInProgress(signingSession, SigningSessionStatus.InProgress);

            await ValidateIsNotExpiredAsync(signingSession);

            return await this.participantProcessingService.RetrieveSignerAsync(
                signingSession.Id, signingAction.ParticipantId.Value, cancellationToken);
        }, cancellationToken);

        public ValueTask<Participant> ConfirmSignerAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningActionWithParticipant(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            ValidateIsInProgress(signingSession, SigningSessionStatus.InProgress);

            await ValidateIsNotExpiredAsync(signingSession);

            Participant participant =
                await this.participantProcessingService.ConfirmParticipantAsync(
                    signingSession.Id, signingAction.ParticipantId.Value, cancellationToken);

            await RecordAsync(
                signingSession,
                signingAction,
                AuditEventType.ParticipantConfirmed,
                signingAction.ParticipantId,
                cancellationToken);

            return participant;
        }, cancellationToken);

        public ValueTask<List<SigningSession>> RetrieveSigningSessionsByStatusAsync(
            Guid tenantId,
            SigningSessionStatus status,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTenantId(tenantId);

            return await this.signingSessionProcessingService.RetrieveSigningSessionsByStatusAsync(
                tenantId, status, cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningSession> ExpireSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningAction(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            await ValidateIsPastExpirationAsync(signingSession);

            signingSession =
                await this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    signingSession.Id, SigningSessionStatus.Expired, cancellationToken);

            await RecordAsync(
                signingSession, signingAction, AuditEventType.SessionExpired, participantId: null, cancellationToken);

            return signingSession;
        }, cancellationToken);

        public ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIds(tenantId, signingSessionId);

            SigningSession signingSession =
                await this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    signingSessionId, cancellationToken);

            ValidateTenant(tenantId, signingSession);

            return await this.participantProcessingService.RetrieveParticipantsAsync(
                signingSession.Id, cancellationToken);
        }, cancellationToken);
    }
}
