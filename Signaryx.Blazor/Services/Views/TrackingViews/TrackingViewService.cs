// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.TrackingViews;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.TrackingViews
{
    internal partial class TrackingViewService : ITrackingViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly ILoggingBroker loggingBroker;

        public TrackingViewService(
            ISignaryxBroker signaryxBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<TrackingView> RetrieveTrackingViewAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            if (signingSession is { ProviderName: not null, Status: SigningSessionStatus.InProgress })
            {
                signingSession = await this.signaryxBroker.RefreshProviderSigningSessionAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);
            }

            return await CreateTrackingViewAsync(signingSession, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<string>> RemindSignersAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningAction(signingAction);

            List<Participant> remindedParticipants =
                await this.signaryxBroker.RemindSignersAsync(
                    signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);

            return remindedParticipants.Select(participant => participant.Name).ToList();
        }, cancellationToken);

        public ValueTask<TrackingView> CancelAgreementAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSigningActionOnCancel(signingAction);

            SigningSession signingSession =
                await RetrieveSigningSessionAsync(signingAction, cancellationToken);

            SigningSession cancelledSigningSession = signingSession.ProviderName is null
                ? await this.signaryxBroker.CancelSigningSessionAsync(signingAction, cancellationToken)
                : await this.signaryxBroker.CancelProviderSigningSessionAsync(signingAction, cancellationToken);

            return await CreateTrackingViewAsync(cancelledSigningSession, cancellationToken);
        }, cancellationToken);

        private async ValueTask<SigningSession> RetrieveSigningSessionAsync(
            SigningAction signingAction,
            CancellationToken cancellationToken)
        {
            return await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                signingAction.TenantId, signingAction.SigningSessionId, cancellationToken);
        }

        private async ValueTask<TrackingView> CreateTrackingViewAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            Document document = await this.signaryxBroker.RetrieveDocumentByIdAsync(
                signingSession.DocumentId, cancellationToken);

            ValidateDocument(document, signingSession);

            List<Participant> participants = await this.signaryxBroker.RetrieveParticipantsAsync(
                signingSession.TenantId, signingSession.Id, cancellationToken);

            List<AuditEvent> auditEvents = await this.signaryxBroker.RetrieveAuditTrailAsync(
                signingSession.TenantId, signingSession.Id, cancellationToken);

            return new TrackingView
            {
                DocumentName = document.Name,
                ProviderName = signingSession.ProviderName,
                ExpirationDate = signingSession.ExpirationDate,
                Status = signingSession.Status,
                Signers = MapToSignerTrackingViews(participants, signingSession),

                AuditEvents = auditEvents.Select(auditEvent =>
                    MapToAuditEventView(auditEvent, participants))
                        .ToList()
            };
        }

        private static List<SignerTrackingView> MapToSignerTrackingViews(
            List<Participant> participants,
            SigningSession signingSession)
        {
            int? currentOrder = participants.Where(participant => participant.Status == ParticipantStatus.Pending)
                .Min(participant => (int?)participant.SigningOrder);

            return participants.OrderBy(participant => participant.SigningOrder)
                .Select(participant => new SignerTrackingView
                {
                    Name = participant.Name,
                    Email = participant.Email,
                    Role = participant.Role,
                    SigningOrder = participant.SigningOrder,
                    Status = FindStatus(participant, currentOrder, signingSession),
                    AnsweredDate = participant.CompletedDate
                }).ToList();
        }

        private static SignerTrackingStatus FindStatus(
            Participant participant,
            int? currentOrder,
            SigningSession signingSession)
        {
            return participant.Status switch
            {
                ParticipantStatus.Signed => SignerTrackingStatus.Signed,
                ParticipantStatus.Declined => SignerTrackingStatus.Declined,
                _ when signingSession.Status == SigningSessionStatus.Created => SignerTrackingStatus.Waiting,
                _ when signingSession.Status != SigningSessionStatus.InProgress => SignerTrackingStatus.Closed,
                _ when participant.SigningOrder == currentOrder => SignerTrackingStatus.Turn,
                _ => SignerTrackingStatus.Waiting
            };
        }

        private static AuditEventView MapToAuditEventView(AuditEvent auditEvent, List<Participant> participants)
        {
            string signerName = participants.Find(participant =>
                participant.Id == auditEvent.ParticipantId)?.Name;

            return new AuditEventView
            {
                SequenceNumber = auditEvent.SequenceNumber,
                Description = Describe(auditEvent.Type, signerName),
                ActorId = auditEvent.ActorId,
                Detail = auditEvent.Detail,
                Hash = auditEvent.Hash,
                CreatedDate = auditEvent.CreatedDate
            };
        }

        private static string Describe(AuditEventType auditEventType, string signerName)
        {
            return auditEventType switch
            {
                AuditEventType.SessionCreated => "Agreement created",
                AuditEventType.SessionStarted => "Sent for signature",
                AuditEventType.ParticipantConfirmed => $"{signerName} confirmed a one-time code",
                AuditEventType.ParticipantSigned => $"{signerName} signed",
                AuditEventType.ParticipantDeclined => $"{signerName} declined",
                AuditEventType.SessionCompleted => "Everyone signed",
                AuditEventType.SessionCancelled => "Agreement cancelled",
                AuditEventType.SessionExpired => "Agreement expired",
                _ => auditEventType.ToString()
            };
        }
    }
}
