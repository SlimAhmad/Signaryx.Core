// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningSessions
{
    // Signaryx checks the rest, such as whose turn it is. This only checks what the calls can't do without.
    internal partial class SigningSessionService
    {
        private static void ValidateSigningActionIsNotNull(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing action is null.");
            }
        }

        private static void ValidateSigningWebhookIsNotNull(SigningWebhook signingWebhook)
        {
            if (signingWebhook is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing webhook is null.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningSessionException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningSessionException.ThrowIfContainsErrors();
        }
    }
}
