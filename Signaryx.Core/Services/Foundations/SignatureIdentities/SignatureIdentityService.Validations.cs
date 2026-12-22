// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal partial class SignatureIdentityService
    {
        private static void ValidateSignatureIdentityOnAdd(SignatureIdentity signatureIdentity)
        {
            ValidateSignatureIdentityIsNotNull(signatureIdentity);

            Validate(
                (Rule: IsInvalid(signatureIdentity.Id), Parameter: nameof(SignatureIdentity.Id)),
                (Rule: IsInvalid(signatureIdentity.TenantId),
                Parameter: nameof(SignatureIdentity.TenantId)),
                (Rule: IsInvalid(signatureIdentity.UserId),
                Parameter: nameof(SignatureIdentity.UserId)),
                (Rule: IsInvalid(signatureIdentity.Name),
                Parameter: nameof(SignatureIdentity.Name)),
                (Rule: IsInvalid(signatureIdentity.Image),
                Parameter: nameof(SignatureIdentity.Image)),
                (Rule: IsInvalid(signatureIdentity.EffectiveDate),
                Parameter: nameof(SignatureIdentity.EffectiveDate)),
                (Rule: IsInvalid(signatureIdentity.CreatedDate),
                Parameter: nameof(SignatureIdentity.CreatedDate)),
                (Rule: IsLongerThan(signatureIdentity.UserId, maxLength: 255),
                Parameter: nameof(SignatureIdentity.UserId)),
                (Rule: IsLongerThan(signatureIdentity.Name, maxLength: 255),
                Parameter: nameof(SignatureIdentity.Name)),
                (Rule: IsLongerThan(signatureIdentity.Title, maxLength: 255),
                Parameter: nameof(SignatureIdentity.Title)));
        }

        private static void ValidateSignatureIdentityIsNotNull(SignatureIdentity signatureIdentity)
        {
            if (signatureIdentity is null)
            {
                throw new NullSignatureIdentityException(
                    message: "Signature identity is null.");
            }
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

        private static dynamic IsInvalid(byte[] image) => new
        {
            Condition = image is null || image.Length == 0,
            Message = "Required"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Required"
        };

        private static dynamic IsLongerThan(string text, int maxLength) => new
        {
            Condition = text?.Length > maxLength,
            Message = $"Must be {maxLength} characters or fewer"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSignatureIdentityException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSignatureIdentityException.ThrowIfContainsErrors();
        }
    }
}
