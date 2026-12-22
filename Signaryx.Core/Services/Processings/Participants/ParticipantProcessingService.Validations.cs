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
