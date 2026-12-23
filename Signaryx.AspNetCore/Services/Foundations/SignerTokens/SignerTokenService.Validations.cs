// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions;

namespace Signaryx.AspNetCore.Services.Foundations.SignerTokens
{
    internal partial class SignerTokenService
    {
        private static void ValidateSigner(Signer signer, DateTimeOffset expirationDate)
        {
            if (signer is null)
            {
                throw new NullSignerTokenException(
                    message: "Signer is null.");
            }

            Validate(
                (Rule: IsInvalid(signer.TenantId), Parameter: nameof(Signer.TenantId)),
                (Rule: IsInvalid(signer.SigningSessionId), Parameter: nameof(Signer.SigningSessionId)),
                (Rule: IsInvalid(signer.ParticipantId), Parameter: nameof(Signer.ParticipantId)),
                (Rule: IsInvalid(expirationDate), Parameter: nameof(expirationDate)));
        }

        private static void ValidateSignerToken(string signerToken) =>
            Validate((Rule: IsInvalid(signerToken), Parameter: nameof(signerToken)));

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Date is required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSignerTokenException =
                new InvalidSignerTokenException(
                    message: "Signer token is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSignerTokenException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSignerTokenException.ThrowIfContainsErrors();
        }
    }
}
