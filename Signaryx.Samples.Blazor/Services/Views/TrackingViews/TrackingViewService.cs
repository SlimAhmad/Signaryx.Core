// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews;

namespace Signaryx.Samples.Blazor.Services.Views.TrackingViews
{
    public partial class TrackingViewService : ITrackingViewService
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
            AgreementView agreementView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateAgreementView(agreementView);

            SigningSession signingSession = agreementView.ProviderName is null
                ? await this.signaryxBroker.RetrieveSigningSessionByIdAsync(
                    SampleTenant.Id, agreementView.Id, cancellationToken)
                : await this.signaryxBroker.RefreshProviderSigningSessionAsync(
                    SampleTenant.Id, agreementView.Id, cancellationToken);

            return await CreateTrackingViewAsync(agreementView, signingSession, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<string>> RemindSignersAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateAgreementView(agreementView);

            List<Participant> remindedParticipants =
                await this.signaryxBroker.RemindSignersAsync(
                    SampleTenant.Id, agreementView.Id, cancellationToken);

            return remindedParticipants.Select(participant => participant.Name).ToList();
        }, cancellationToken);

        public ValueTask<TrackingView> CancelAgreementAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateAgreementView(agreementView);

            var signingAction = new SigningAction
            {
                TenantId = SampleTenant.Id,
                SigningSessionId = agreementView.Id,
                ActorId = SampleTenant.SenderEmail
            };

            SigningSession signingSession = agreementView.ProviderName is null
                ? await this.signaryxBroker.CancelSigningSessionAsync(signingAction, cancellationToken)
                : await this.signaryxBroker.CancelProviderSigningSessionAsync(signingAction, cancellationToken);

            return await CreateTrackingViewAsync(agreementView, signingSession, cancellationToken);
        }, cancellationToken);

        private async ValueTask<TrackingView> CreateTrackingViewAsync(
            AgreementView agreementView,
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            List<AuditEvent> auditEvents =
                await this.signaryxBroker.RetrieveAuditTrailAsync(
                    SampleTenant.Id, signingSession.Id, cancellationToken);

            return new TrackingView
            {
                Status = signingSession.Status,
                Signers = MapToSignerTrackingViews(agreementView.Signers, signingSession, auditEvents),

                AuditEvents = auditEvents.Select(auditEvent =>
                    MapToAuditEventView(auditEvent, agreementView.Signers))
                        .ToList()
            };
        }

        // Signaryx can't list the people of a session yet, so who signed is read from the audit trail.
        private static List<SignerTrackingView> MapToSignerTrackingViews(
            List<SignerView> signerViews,
            SigningSession signingSession,
            List<AuditEvent> auditEvents)
        {
            Dictionary<SignerView, AuditEvent> answers = signerViews.ToDictionary(
                signerView => signerView,
                signerView => auditEvents.LastOrDefault(auditEvent => IsAnswerOf(signerView, auditEvent)));

            int? currentOrder = signerViews.Where(signerView => answers[signerView] is null)
                .Min(signerView => (int?)signerView.SigningOrder);

            return signerViews.OrderBy(signerView => signerView.SigningOrder)
                .Select(signerView => new SignerTrackingView
                {
                    Name = signerView.Name,
                    Email = signerView.Email,
                    Role = signerView.Role,
                    SigningOrder = signerView.SigningOrder,
                    Status = FindStatus(signerView, answers[signerView], currentOrder, signingSession),
                    AnsweredDate = answers[signerView]?.CreatedDate
                }).ToList();
        }

        private static bool IsAnswerOf(SignerView signerView, AuditEvent auditEvent) =>
            auditEvent.ParticipantId == signerView.Id
                && auditEvent.Type is (AuditEventType.ParticipantSigned or AuditEventType.ParticipantDeclined);

        private static SignerTrackingStatus FindStatus(
            SignerView signerView,
            AuditEvent answer,
            int? currentOrder,
            SigningSession signingSession)
        {
            return answer?.Type switch
            {
                AuditEventType.ParticipantSigned => SignerTrackingStatus.Signed,
                AuditEventType.ParticipantDeclined => SignerTrackingStatus.Declined,
                _ when signingSession.Status != SigningSessionStatus.InProgress => SignerTrackingStatus.Closed,
                _ when signerView.SigningOrder == currentOrder => SignerTrackingStatus.Turn,
                _ => SignerTrackingStatus.Waiting
            };
        }

        private static AuditEventView MapToAuditEventView(AuditEvent auditEvent, List<SignerView> signerViews)
        {
            string signerName = signerViews.Find(signerView => signerView.Id == auditEvent.ParticipantId)?.Name;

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
