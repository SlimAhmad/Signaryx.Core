// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningCompletions
{
    internal partial class SigningCompletionCoordinationService
    {
        private static void ValidateIsCompleted(SigningSession signingSession) =>
            Validate((Rule: IsNotCompleted(signingSession.Status), Parameter: nameof(SigningSession.Status)));

        private static dynamic IsNotCompleted(SigningSessionStatus status) => new
        {
            Condition = status is not SigningSessionStatus.Completed,
            Message = "Signing session is not completed"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningCompletionCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningCompletionCoordinationException.ThrowIfContainsErrors();
        }
    }
}
