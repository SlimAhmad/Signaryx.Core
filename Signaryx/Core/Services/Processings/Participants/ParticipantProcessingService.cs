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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.Participants;

namespace Signaryx.Core.Services.Processings.Participants
{
    internal partial class ParticipantProcessingService : IParticipantProcessingService
    {
        private readonly IParticipantService participantService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ParticipantProcessingService(
            IParticipantService participantService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.participantService = participantService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Participant>> EnsureParticipantsAsync(
            Guid signingSessionId,
            List<Participant> participants,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateParticipantsOnEnsure(signingSessionId, participants);

            List<Participant> existingParticipants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            var ensuredParticipants = new List<Participant>();

            foreach (Participant participant in participants)
            {
                Participant existingParticipant =
                    existingParticipants.SingleOrDefault(existing => existing.Id == participant.Id);

                if (existingParticipant is null)
                {
                    existingParticipant =
                        await this.participantService.AddParticipantAsync(
                            participant, cancellationToken);
                }
                else
                {
                    ValidateAgainstExistingParticipant(participant, existingParticipant);
                }

                ensuredParticipants.Add(existingParticipant);
            }

            return ensuredParticipants;
        }, cancellationToken);

        public ValueTask<Participant> CompleteParticipantAsync(
            Guid signingSessionId,
            Guid participantId,
            ParticipantStatus status,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOnComplete(signingSessionId, participantId, status);

            List<Participant> participants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            Participant participant =
                participants.SingleOrDefault(existing => existing.Id == participantId);

            ValidateParticipantIsFound(participant, participantId);

            if (participant.Status == status)
            {
                return participant;
            }

            ValidateTurn(participant, participants);

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            ValidateIsConfirmed(participant, currentDate);
            participant.Status = status;
            participant.CompletedDate = currentDate;

            return await this.participantService.ModifyParticipantAsync(
                participant, cancellationToken);
        }, cancellationToken);

        public ValueTask<bool> HaveAllParticipantsSignedAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            List<Participant> participants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            return participants.Count > 0
                && participants.All(participant => participant.Status == ParticipantStatus.Signed);
        }, cancellationToken);

        public ValueTask<Participant> RetrieveSignerAsync(
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIds(signingSessionId, participantId);

            List<Participant> participants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            return FindSigner(participants, participantId);
        }, cancellationToken);

        private static Participant FindSigner(List<Participant> participants, Guid participantId)
        {
            Participant participant =
                participants.SingleOrDefault(existing => existing.Id == participantId);

            ValidateParticipantIsFound(participant, participantId);
            ValidateIsPending(participant);
            ValidateTurn(participant, participants);

            return participant;
        }

        public ValueTask<Participant> ConfirmParticipantAsync(
            Guid signingSessionId,
            Guid participantId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIds(signingSessionId, participantId);

            List<Participant> participants =
                await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    signingSessionId, cancellationToken);

            Participant participant = FindSigner(participants, participantId);

            participant.ConfirmedDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            return await this.participantService.ModifyParticipantAsync(
                participant, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Participant>> RetrieveParticipantsAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            return await this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                signingSessionId, cancellationToken);
        }, cancellationToken);
    }
}
