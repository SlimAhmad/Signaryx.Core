// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Services.Foundations.SignatureFields
{
    internal partial class SignatureFieldService
    {
        // Rounded fractions, such as 0.6666667 and 0.3333334, can add up to slightly more than 1.
        private const double RoundingTolerance = 0.000001;

        private async ValueTask ValidateSignatureFieldOnAddAsync(SignatureField signatureField)
        {
            ValidateSignatureFieldIsNotNull(signatureField);

            Validate(
                (Rule: IsInvalid(signatureField.Id), Parameter: nameof(SignatureField.Id)),

                (Rule: IsInvalid(signatureField.TenantId),
                Parameter: nameof(SignatureField.TenantId)),

                (Rule: IsInvalid(signatureField.SigningSessionId),
                Parameter: nameof(SignatureField.SigningSessionId)),

                (Rule: IsInvalid(signatureField.ParticipantId),
                Parameter: nameof(SignatureField.ParticipantId)),

                (Rule: IsInvalid(signatureField.PageNumber),
                Parameter: nameof(SignatureField.PageNumber)),

                (Rule: IsInvalidPosition(signatureField.Left),
                Parameter: nameof(SignatureField.Left)),

                (Rule: IsInvalidPosition(signatureField.Top),
                Parameter: nameof(SignatureField.Top)),

                (Rule: IsInvalidLength(signatureField.Left, signatureField.Width),
                Parameter: nameof(SignatureField.Width)),

                (Rule: IsInvalidLength(signatureField.Top, signatureField.Height),
                Parameter: nameof(SignatureField.Height)),

                (Rule: IsInvalid(signatureField.CreatedDate),
                Parameter: nameof(SignatureField.CreatedDate)),

                (Rule: IsNotEmpty(signatureField.Image), Parameter: nameof(SignatureField.Image)),

                (Rule: IsNotEmpty(signatureField.SignedDate),
                Parameter: nameof(SignatureField.SignedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signatureField.CreatedDate),
                Parameter: nameof(SignatureField.CreatedDate)));
        }

        private static void ValidateSigningSessionId(Guid signingSessionId) =>
            Validate((Rule: IsInvalid(signingSessionId), Parameter: nameof(SignatureField.SigningSessionId)));

        private async ValueTask ValidateSignatureFieldOnModifyAsync(SignatureField signatureField)
        {
            ValidateSignatureFieldIsNotNull(signatureField);

            Validate(
                (Rule: IsInvalid(signatureField.Id), Parameter: nameof(SignatureField.Id)),

                (Rule: IsInvalid(signatureField.Image), Parameter: nameof(SignatureField.Image)),

                (Rule: IsNotSupported(signatureField.Image), Parameter: nameof(SignatureField.Image)),

                (Rule: IsTooLarge(signatureField.Image), Parameter: nameof(SignatureField.Image)),

                (Rule: IsInvalid(signatureField.SignedDate.GetValueOrDefault()),
                Parameter: nameof(SignatureField.SignedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signatureField.SignedDate.Value),
                Parameter: nameof(SignatureField.SignedDate)));
        }

        private static void ValidateSignatureFieldIsFound(SignatureField maybeSignatureField, Guid signatureFieldId)
        {
            if (maybeSignatureField is null)
            {
                throw new NotFoundSignatureFieldException(
                    message: $"Signature field with id {signatureFieldId} was not found.");
            }
        }

        // A field is signed once, so only the image and its date may ever change.
        private static void ValidateAgainstStorageSignatureField(
            SignatureField signatureField,
            SignatureField storageSignatureField)
        {
            Validate(
                (Rule: IsChanged(signatureField.TenantId, storageSignatureField.TenantId),
                Parameter: nameof(SignatureField.TenantId)),

                (Rule: IsChanged(signatureField.SigningSessionId, storageSignatureField.SigningSessionId),
                Parameter: nameof(SignatureField.SigningSessionId)),

                (Rule: IsChanged(signatureField.ParticipantId, storageSignatureField.ParticipantId),
                Parameter: nameof(SignatureField.ParticipantId)),

                (Rule: IsChanged(signatureField.PageNumber, storageSignatureField.PageNumber),
                Parameter: nameof(SignatureField.PageNumber)),

                (Rule: IsChanged(signatureField.Left, storageSignatureField.Left),
                Parameter: nameof(SignatureField.Left)),

                (Rule: IsChanged(signatureField.Top, storageSignatureField.Top),
                Parameter: nameof(SignatureField.Top)),

                (Rule: IsChanged(signatureField.Width, storageSignatureField.Width),
                Parameter: nameof(SignatureField.Width)),

                (Rule: IsChanged(signatureField.Height, storageSignatureField.Height),
                Parameter: nameof(SignatureField.Height)),

                (Rule: IsChanged(signatureField.CreatedDate, storageSignatureField.CreatedDate),
                Parameter: nameof(SignatureField.CreatedDate)),

                (Rule: IsAlreadySigned(storageSignatureField.SignedDate),
                Parameter: nameof(SignatureField.SignedDate)));
        }

        private static void ValidateSignatureFieldIsNotNull(SignatureField signatureField)
        {
            if (signatureField is null)
            {
                throw new NullSignatureFieldException(
                    message: "Signature field is null.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(int pageNumber) => new
        {
            Condition = pageNumber < 1,
            Message = "Must be 1 or higher"
        };

        private static dynamic IsInvalidLength(double position, double length) => new
        {
            Condition = length is not > 0 || position + length > 1 + RoundingTolerance,
            Message = "Must be more than 0 and stay on the page"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Required"
        };

        private static dynamic IsInvalidPosition(double position) => new
        {
            Condition = position is not (>= 0 and < 1),
            Message = "Must be from 0 up to 1"
        };

        private static dynamic IsNotEmpty(object value) => new
        {
            Condition = value is not null,
            Message = "Must be empty when added"
        };

        private static dynamic IsInvalid(byte[] image) => new
        {
            Condition = image is null || image.Length == 0,
            Message = "Required"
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

        private static dynamic IsAlreadySigned(DateTimeOffset? storageSignedDate) => new
        {
            Condition = storageSignedDate is not null,
            Message = "Already signed"
        };

        private static dynamic IsChanged<T>(T value, T storageValue) => new
        {
            Condition = EqualityComparer<T>.Default.Equals(value, storageValue) is false,
            Message = "Must not change"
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
            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSignatureFieldException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSignatureFieldException.ThrowIfContainsErrors();
        }
    }
}
