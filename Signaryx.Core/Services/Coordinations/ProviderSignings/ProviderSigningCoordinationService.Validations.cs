// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.ProviderSignings
{
    internal partial class ProviderSigningCoordinationService
    {
        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullProviderSigningCoordinationException(
                    message: "Signing action is null.");
            }
        }

        private static void ValidateHasProvider(SigningSession signingSession)
        {
            Validate(
                (Rule: IsMissing(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)));
        }

        private static dynamic IsMissing(string providerName) => new
        {
            Condition = providerName is null,
            Message = "Signing session has no provider"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidProviderSigningCoordinationException =
                new InvalidProviderSigningCoordinationException(
                    message: "Provider signing is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidProviderSigningCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidProviderSigningCoordinationException.ThrowIfContainsErrors();
        }
    }
}
