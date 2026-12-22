// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningCodeMessages
{
    internal partial class SigningCodeMessageService
    {
        private static void ValidateSigningCodeMessageIsNotNull(SigningCodeMessage signingCodeMessage)
        {
            if (signingCodeMessage is null)
            {
                throw new NullSigningCodeMessageException(
                    message: "Signing code message is null.");
            }
        }

        private static void ValidateSigningCodeMessage(SigningCodeMessage signingCodeMessage)
        {
            ValidateSigningCodeMessageIsNotNull(signingCodeMessage);

            Validate(
                (Rule: IsInvalid(signingCodeMessage.TenantId),
                Parameter: nameof(SigningCodeMessage.TenantId)),

                (Rule: IsInvalid(signingCodeMessage.SigningSessionId),
                Parameter: nameof(SigningCodeMessage.SigningSessionId)),

                (Rule: IsInvalid(signingCodeMessage.ParticipantId),
                Parameter: nameof(SigningCodeMessage.ParticipantId)),

                (Rule: IsInvalid(signingCodeMessage.Name),
                Parameter: nameof(SigningCodeMessage.Name)),

                (Rule: IsInvalid(signingCodeMessage.Email),
                Parameter: nameof(SigningCodeMessage.Email)),

                (Rule: IsInvalid(signingCodeMessage.Code),
                Parameter: nameof(SigningCodeMessage.Code)),

                (Rule: IsInvalid(signingCodeMessage.ExpirationDate),
                Parameter: nameof(SigningCodeMessage.ExpirationDate)));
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

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningCodeMessageException =
                new InvalidSigningCodeMessageException(
                    message: "Signing code message is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningCodeMessageException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningCodeMessageException.ThrowIfContainsErrors();
        }
    }
}
