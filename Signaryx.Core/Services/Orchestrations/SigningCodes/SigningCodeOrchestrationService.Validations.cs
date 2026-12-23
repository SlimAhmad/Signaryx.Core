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
                Parameter: nameof(SigningCode.CreatedDate)),

                (Rule: IsTooMany(signingCodes, currentDate),
                Parameter: nameof(SigningCode.CreatedDate)));
        }

        private static dynamic IsTooSoon(List<SigningCode> signingCodes, DateTimeOffset currentDate) => new
        {
            Condition = signingCodes.Any(signingCode =>
                signingCode.CreatedDate > currentDate.AddSeconds(-60)),

            Message = "Wait a minute before asking for another code"
        };

        // With 5 attempts for each code, this keeps guessing hopeless: at most 50 tries a day in a million.
        private static dynamic IsTooMany(List<SigningCode> signingCodes, DateTimeOffset currentDate) => new
        {
            Condition = signingCodes.Count(signingCode =>
                signingCode.CreatedDate > currentDate.AddDays(-1)) >= 10,

            Message = "Too many codes were sent, try again tomorrow"
        };

        private static void ValidateIsCorrect(bool isCorrect, string code) =>
            Validate((Rule: IsWrong(isCorrect), Parameter: nameof(code)));

        private static dynamic IsWrong(bool isCorrect) => new
        {
            Condition = isCorrect is false,
            Message = "Code is wrong"
        };

        private static void ValidateOnConfirm(Guid participantId, string code)
        {
            Validate(
                (Rule: IsInvalid(participantId), Parameter: nameof(SigningCode.ParticipantId)),
                (Rule: IsInvalid(code), Parameter: nameof(code)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static void ValidateIsUsable(SigningCode signingCode, DateTimeOffset currentDate, string code) =>
            Validate((Rule: IsNotUsable(signingCode, currentDate), Parameter: nameof(code)));

        private static dynamic IsNotUsable(SigningCode signingCode, DateTimeOffset currentDate) => new
        {
            Condition = signingCode is null
                || signingCode.Status != SigningCodeStatus.Pending
                || signingCode.ExpirationDate <= currentDate
                || signingCode.FailedAttempts >= 5,

            Message = "Ask for a new code"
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
