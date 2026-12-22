// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;

namespace Signaryx.Core.Services.Processings.Participants
{
    internal partial class ParticipantProcessingService
    {
        private static void ValidateParticipantsAreNotNull(List<Participant> participants)
        {
            if (participants is null || participants.Contains(item: null))
            {
                throw new NullParticipantProcessingException(
                    message: "Participants are null.");
            }
        }

        private static void ValidateParticipantsOnEnsure(Guid signingSessionId, List<Participant> participants)
        {
            ValidateParticipantsAreNotNull(participants);

            Validate(
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(Participant.SigningSessionId)),
                (Rule: IsEmpty(participants), Parameter: nameof(participants)),

                (Rule: IsOutside(participants, signingSessionId),
                Parameter: nameof(Participant.SigningSessionId)),

                (Rule: IsRepeated(participants), Parameter: nameof(Participant.Id)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsEmpty(List<Participant> participants) => new
        {
            Condition = participants.Count == 0,
            Message = "At least one is required"
        };

        private static dynamic IsOutside(List<Participant> participants, Guid signingSessionId) => new
        {
            Condition = participants.Any(participant => participant.SigningSessionId != signingSessionId),
            Message = "Must be the same for every participant"
        };

        private static dynamic IsRepeated(List<Participant> participants) => new
        {
            Condition = participants.Select(participant => participant.Id).Distinct().Count() != participants.Count,
            Message = "Must be different for every participant"
        };

        private static void ValidateAgainstExistingParticipant(
            Participant participant,
            Participant existingParticipant)
        {
            Validate(
                (Rule: IsDifferent(participant.TenantId, existingParticipant.TenantId),
                Parameter: nameof(Participant.TenantId)),

                (Rule: IsDifferent(participant.Name, existingParticipant.Name),
                Parameter: nameof(Participant.Name)),

                (Rule: IsDifferent(participant.Email, existingParticipant.Email),
                Parameter: nameof(Participant.Email)),

                (Rule: IsDifferent(participant.Role, existingParticipant.Role),
                Parameter: nameof(Participant.Role)),

                (Rule: IsDifferent(participant.SigningOrder, existingParticipant.SigningOrder),
                Parameter: nameof(Participant.SigningOrder)),

                (Rule: IsDifferent(participant.RequiresCode, existingParticipant.RequiresCode),
                Parameter: nameof(Participant.RequiresCode)));
        }

        private static dynamic IsDifferent<T>(T value, T existingValue) => new
        {
            Condition = EqualityComparer<T>.Default.Equals(value, existingValue) is false,
            Message = "Does not match the existing participant"
        };

        private static void ValidateOnComplete(
            Guid signingSessionId,
            Guid participantId,
            ParticipantStatus status)
        {
            Validate(
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(Participant.SigningSessionId)),
                (Rule: IsInvalid(participantId), Parameter: nameof(Participant.Id)),
                (Rule: IsPending(status), Parameter: nameof(Participant.Status)));
        }

        private static dynamic IsPending(ParticipantStatus status) => new
        {
            Condition = status == ParticipantStatus.Pending,
            Message = "Must be Signed or Declined"
        };

        private static void ValidateParticipantIsFound(Participant maybeParticipant, Guid participantId)
        {
            if (maybeParticipant is null)
            {
                throw new NotFoundParticipantProcessingException(
                    message: $"Participant with id {participantId} was not found in this signing session.");
            }
        }

        private static void ValidateTurn(Participant participant, List<Participant> participants) =>
            Validate((Rule: IsNotTurn(participant, participants), Parameter: nameof(Participant.SigningOrder)));

        private static dynamic IsNotTurn(Participant participant, List<Participant> participants) => new
        {
            Condition = participants.Any(other =>
                other.SigningOrder < participant.SigningOrder
                    && other.Status != ParticipantStatus.Signed),

            Message = "Earlier participants must sign first"
        };

        private static void ValidateSigningSessionId(Guid signingSessionId) =>
            Validate((Rule: IsInvalid(signingSessionId), Parameter: nameof(Participant.SigningSessionId)));

        private static void ValidateIsConfirmed(Participant participant, DateTimeOffset currentDate) =>
            Validate((Rule: IsNotConfirmed(participant, currentDate), Parameter: nameof(Participant.ConfirmedDate)));

        // Long enough to read and sign, and short enough that a screen left open cannot be used later.
        private static dynamic IsNotConfirmed(Participant participant, DateTimeOffset currentDate) => new
        {
            Condition = participant.RequiresCode
                && (participant.ConfirmedDate is null
                    || participant.ConfirmedDate < currentDate.AddMinutes(-30)),

            Message = "Confirm a one-time code first"
        };

        private static void ValidateIds(Guid signingSessionId, Guid participantId)
        {
            Validate(
                (Rule: IsInvalid(signingSessionId), Parameter: nameof(Participant.SigningSessionId)),
                (Rule: IsInvalid(participantId), Parameter: nameof(Participant.Id)));
        }

        private static void ValidateIsPending(Participant participant) =>
            Validate((Rule: IsCompleted(participant.Status), Parameter: nameof(Participant.Status)));

        private static dynamic IsCompleted(ParticipantStatus status) => new
        {
            Condition = status != ParticipantStatus.Pending,
            Message = "Already signed or declined"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidParticipantProcessingException =
                new InvalidParticipantProcessingException(
                    message: "Participant is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidParticipantProcessingException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidParticipantProcessingException.ThrowIfContainsErrors();
        }
    }
}
