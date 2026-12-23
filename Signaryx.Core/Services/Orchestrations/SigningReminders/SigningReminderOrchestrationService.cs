// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.SigningReminders;
using Signaryx.Core.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Orchestrations.SigningReminders
{
    internal partial class SigningReminderOrchestrationService : ISigningReminderOrchestrationService
    {
        private readonly ISigningSessionService signingSessionService;
        private readonly IParticipantService participantService;
        private readonly ISigningReminderService signingReminderService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningReminderOrchestrationService(
            ISigningSessionService signingSessionService,
            IParticipantService participantService,
            ISigningReminderService signingReminderService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingSessionService = signingSessionService;
            this.participantService = participantService;
            this.signingReminderService = signingReminderService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Participant>> RemindSignersAsync(
            Guid tenantId,
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIds(tenantId, signingSessionId);

            SigningSession signingSession =
                await this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    signingSessionId, cancellationToken);

            ValidateTenant(tenantId, signingSession);

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            ValidateIsOpen(signingSession, currentDate);

            List<Participant> participants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    signingSession.Id, cancellationToken);

            List<Participant> waitingSigners =
                FindSigners(participants).Where(signer =>
                    HasWaitedLongEnough(signer, signingSession, participants, currentDate))
                        .ToList();

            List<Participant> remindedParticipants = [];

            foreach (Participant signer in waitingSigners)
            {
                // Recorded first: a reminder that fails to send is missed until the next day, never sent twice.
                signer.RemindedDate =
                    await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

                Participant remindedParticipant =
                    await this.participantService.ModifyParticipantAsync(
                        signer, cancellationToken);

                await this.signingReminderService.SendSigningReminderAsync(
                    CreateSigningReminder(signingSession, signer), cancellationToken);

                remindedParticipants.Add(remindedParticipant);
            }

            return remindedParticipants;
        }, cancellationToken);

        // Everyone with the lowest order that is still pending can sign now.
        private static List<Participant> FindSigners(List<Participant> participants)
        {
            List<Participant> pendingParticipants =
                participants.Where(participant => participant.Status == ParticipantStatus.Pending)
                    .ToList();

            return pendingParticipants.Where(participant =>
                participant.SigningOrder == pendingParticipants.Min(pending => pending.SigningOrder))
                    .ToList();
        }

        // A little less than a day, so a job that runs at the same time every day never skips one.
        private static bool HasWaitedLongEnough(
            Participant signer,
            SigningSession signingSession,
            List<Participant> participants,
            DateTimeOffset currentDate)
        {
            DateTimeOffset lastDate =
                participants.Where(participant => participant.SigningOrder < signer.SigningOrder)
                    .Select(participant => participant.CompletedDate)
                        .Append(signer.RemindedDate)
                            .Append(signingSession.UpdatedDate)
                                .Max()
                                    .Value;

            return lastDate <= currentDate.AddHours(-23);
        }

        private static SigningReminder CreateSigningReminder(
            SigningSession signingSession,
            Participant participant)
        {
            return new SigningReminder
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participant.Id,
                Name = participant.Name,
                Email = participant.Email,
                ExpirationDate = signingSession.ExpirationDate
            };
        }
    }
}
