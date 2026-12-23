// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningCodes
{
    // Signaryx checks the rest, such as whose turn it is. This only checks what the calls can't do without.
    internal partial class SigningCodeService
    {
        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningCodeException(
                    message: "Signing action is null.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningCodeException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningCodeException.ThrowIfContainsErrors();
        }
    }
}
