// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SigningCodes
{
    internal partial class SigningCodeOrchestrationService
    {
        private static void ValidateParticipantIsNotNull(Participant participant)
        {
            if (participant is null)
            {
                throw new NullSigningCodeOrchestrationException(
                    message: "Participant is null.");
            }
        }

        private static void ValidateCanSend(List<SigningCode> signingCodes, DateTimeOffset currentDate)
        {
            Validate(
                (Rule: IsTooSoon(signingCodes, currentDate),
                Parameter: nameof(SigningCode.CreatedDate)));
        }

        private static dynamic IsTooSoon(List<SigningCode> signingCodes, DateTimeOffset currentDate) => new
        {
            Condition = signingCodes.Any(signingCode =>
                signingCode.CreatedDate > currentDate.AddSeconds(-60)),

            Message = "Wait a minute before asking for another code"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningCodeOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningCodeOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
