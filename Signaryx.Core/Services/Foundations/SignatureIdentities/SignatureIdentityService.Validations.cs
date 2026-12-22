// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal partial class SignatureIdentityService
    {
        private async ValueTask ValidateSignatureIdentityOnAddAsync(SignatureIdentity signatureIdentity)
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
                Parameter: nameof(SignatureIdentity.Title)),

                (Rule: IsNotSupported(signatureIdentity.Image),
                Parameter: nameof(SignatureIdentity.Image)),

                (Rule: IsTooLarge(signatureIdentity.Image),
                Parameter: nameof(SignatureIdentity.Image)),

                (Rule: IsRevoked(signatureIdentity.RevokedDate),
                Parameter: nameof(SignatureIdentity.RevokedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signatureIdentity.CreatedDate),
                Parameter: nameof(SignatureIdentity.CreatedDate)));
        }

        private async ValueTask ValidateSignatureIdentityOnModifyAsync(SignatureIdentity signatureIdentity)
        {
            ValidateSignatureIdentityIsNotNull(signatureIdentity);

            Validate(
                (Rule: IsInvalid(signatureIdentity.Id), Parameter: nameof(SignatureIdentity.Id)),

                (Rule: IsInvalid(signatureIdentity.RevokedDate.GetValueOrDefault()),
                Parameter: nameof(SignatureIdentity.RevokedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signatureIdentity.RevokedDate.Value),
                Parameter: nameof(SignatureIdentity.RevokedDate)));
        }

        // An approval points to the signature it used, so only the revoked date may ever change.
        private static void ValidateAgainstStorageSignatureIdentity(
            SignatureIdentity signatureIdentity,
            SignatureIdentity storageSignatureIdentity)
        {
            Validate(
                (Rule: IsChanged(signatureIdentity.TenantId, storageSignatureIdentity.TenantId),
                Parameter: nameof(SignatureIdentity.TenantId)),

                (Rule: IsChanged(signatureIdentity.UserId, storageSignatureIdentity.UserId),
                Parameter: nameof(SignatureIdentity.UserId)),

                (Rule: IsChanged(signatureIdentity.Name, storageSignatureIdentity.Name),
                Parameter: nameof(SignatureIdentity.Name)),

                (Rule: IsChanged(signatureIdentity.Title, storageSignatureIdentity.Title),
                Parameter: nameof(SignatureIdentity.Title)),

                (Rule: IsChanged(signatureIdentity.Image, storageSignatureIdentity.Image),
                Parameter: nameof(SignatureIdentity.Image)),

                (Rule: IsChanged(signatureIdentity.EffectiveDate, storageSignatureIdentity.EffectiveDate),
                Parameter: nameof(SignatureIdentity.EffectiveDate)),

                (Rule: IsChanged(signatureIdentity.CreatedDate, storageSignatureIdentity.CreatedDate),
                Parameter: nameof(SignatureIdentity.CreatedDate)),

                (Rule: IsAlreadyRevoked(storageSignatureIdentity.RevokedDate),
                Parameter: nameof(SignatureIdentity.RevokedDate)));
        }

        private static void ValidateSignatureIdentityId(Guid signatureIdentityId) =>
            Validate((Rule: IsInvalid(signatureIdentityId), Parameter: nameof(SignatureIdentity.Id)));

        private static void ValidateSignatureIdentityIsFound(
            SignatureIdentity maybeSignatureIdentity,
            Guid signatureIdentityId)
        {
            if (maybeSignatureIdentity is null)
            {
                throw new NotFoundSignatureIdentityException(
                    message: $"Signature identity with id {signatureIdentityId} was not found.");
            }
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

        private static dynamic IsNotSupported(byte[] image) => new
        {
            Condition = image?.Length > 0 && IsPng(image) is false && IsJpeg(image) is false,
            Message = "Must be a PNG or JPEG image"
        };

        private static bool IsPng(ReadOnlySpan<byte> image) =>
            image.StartsWith<byte>([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

        private static bool IsJpeg(ReadOnlySpan<byte> image) =>
            image.StartsWith<byte>([0xFF, 0xD8, 0xFF]);

        private static dynamic IsTooLarge(byte[] image) => new
        {
            Condition = image?.Length > 1024 * 1024,
            Message = "Must be 1 MB or smaller"
        };

        private static dynamic IsRevoked(DateTimeOffset? revokedDate) => new
        {
            Condition = revokedDate is not null,
            Message = "Must be empty when added"
        };

        private static dynamic IsChanged<T>(T value, T storageValue) => new
        {
            Condition = EqualityComparer<T>.Default.Equals(value, storageValue) is false,
            Message = "Must not change"
        };

        private static dynamic IsChanged(byte[] image, byte[] storageImage) => new
        {
            Condition = image.AsSpan().SequenceEqual(storageImage) is false,
            Message = "Must not change"
        };

        private static dynamic IsAlreadyRevoked(DateTimeOffset? storageRevokedDate) => new
        {
            Condition = storageRevokedDate is not null,
            Message = "Already revoked"
        };

        private async ValueTask<dynamic> IsNotRecentAsync(DateTimeOffset date)
        {
            DateTimeOffset currentDateTime =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            TimeSpan timeDifference = (currentDateTime - date).Duration();

            return new
            {
                Condition = timeDifference > TimeSpan.FromSeconds(60),
                Message = "Date is not recent"
            };
        }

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
