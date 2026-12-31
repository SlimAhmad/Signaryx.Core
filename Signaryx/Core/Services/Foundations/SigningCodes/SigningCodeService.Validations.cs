// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningCodes
{
    internal partial class SigningCodeService
    {
        private async ValueTask ValidateSigningCodeOnAddAsync(SigningCode signingCode)
        {
            ValidateSigningCodeIsNotNull(signingCode);

            Validate(
                (Rule: IsInvalid(signingCode.Id), Parameter: nameof(SigningCode.Id)),
                (Rule: IsInvalid(signingCode.TenantId), Parameter: nameof(SigningCode.TenantId)),

                (Rule: IsInvalid(signingCode.SigningSessionId),
                Parameter: nameof(SigningCode.SigningSessionId)),

                (Rule: IsInvalid(signingCode.ParticipantId),
                Parameter: nameof(SigningCode.ParticipantId)),

                (Rule: IsLessThanOne(signingCode.SendNumber),
                Parameter: nameof(SigningCode.SendNumber)),

                (Rule: IsInvalid(signingCode.Hash), Parameter: nameof(SigningCode.Hash)),

                (Rule: IsInvalid(signingCode.ExpirationDate),
                Parameter: nameof(SigningCode.ExpirationDate)),

                (Rule: IsInvalid(signingCode.CreatedDate),
                Parameter: nameof(SigningCode.CreatedDate)),

                (Rule: IsLongerThan(signingCode.Hash, maxLength: 255),
                Parameter: nameof(SigningCode.Hash)),

                (Rule: IsNotAfter(signingCode.ExpirationDate, signingCode.CreatedDate),
                Parameter: nameof(SigningCode.ExpirationDate)),

                (Rule: IsNotZero(signingCode.FailedAttempts),
                Parameter: nameof(SigningCode.FailedAttempts)),

                (Rule: IsNotPending(signingCode.Status), Parameter: nameof(SigningCode.Status)),

                (Rule: IsNotEmpty(signingCode.AttemptedDate),
                Parameter: nameof(SigningCode.AttemptedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signingCode.CreatedDate),
                Parameter: nameof(SigningCode.CreatedDate)));
        }

        private static void ValidateParticipantId(Guid participantId) =>
            Validate((Rule: IsInvalid(participantId), Parameter: nameof(SigningCode.ParticipantId)));

        private async ValueTask ValidateSigningCodeOnModifyAsync(SigningCode signingCode)
        {
            ValidateSigningCodeIsNotNull(signingCode);

            Validate(
                (Rule: IsInvalid(signingCode.Id), Parameter: nameof(SigningCode.Id)),

                (Rule: IsInvalid(signingCode.AttemptedDate.GetValueOrDefault()),
                Parameter: nameof(SigningCode.AttemptedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signingCode.AttemptedDate.Value),
                Parameter: nameof(SigningCode.AttemptedDate)));
        }

        private static void ValidateSigningCodeIsFound(SigningCode maybeSigningCode, Guid signingCodeId)
        {
            if (maybeSigningCode is null)
            {
                throw new NotFoundSigningCodeException(
                    message: $"Signing code with id {signingCodeId} was not found.");
            }
        }

        // A code is used once, so only its attempts and its status may ever change.
        private static void ValidateAgainstStorageSigningCode(
            SigningCode signingCode,
            SigningCode storageSigningCode)
        {
            Validate(
                (Rule: IsChanged(signingCode.TenantId, storageSigningCode.TenantId),
                Parameter: nameof(SigningCode.TenantId)),

                (Rule: IsChanged(signingCode.SigningSessionId, storageSigningCode.SigningSessionId),
                Parameter: nameof(SigningCode.SigningSessionId)),

                (Rule: IsChanged(signingCode.ParticipantId, storageSigningCode.ParticipantId),
                Parameter: nameof(SigningCode.ParticipantId)),

                (Rule: IsChanged(signingCode.Hash, storageSigningCode.Hash),
                Parameter: nameof(SigningCode.Hash)),

                (Rule: IsChanged(signingCode.ExpirationDate, storageSigningCode.ExpirationDate),
                Parameter: nameof(SigningCode.ExpirationDate)),

                (Rule: IsChanged(signingCode.CreatedDate, storageSigningCode.CreatedDate),
                Parameter: nameof(SigningCode.CreatedDate)),

                (Rule: IsAlreadyUsed(storageSigningCode.Status),
                Parameter: nameof(SigningCode.Status)),

                (Rule: IsNotCounted(signingCode, storageSigningCode),
                Parameter: nameof(SigningCode.FailedAttempts)));
        }

        private static void ValidateSigningCodeIsNotNull(SigningCode signingCode)
        {
            if (signingCode is null)
            {
                throw new NullSigningCodeException(
                    message: "Signing code is null.");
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

        private static dynamic IsNotAfter(DateTimeOffset expirationDate, DateTimeOffset createdDate) => new
        {
            Condition = expirationDate != default && expirationDate <= createdDate,
            Message = $"Must be after {nameof(SigningCode.CreatedDate)}"
        };

        private static dynamic IsLessThanOne(int sendNumber) => new
        {
            Condition = sendNumber < 1,
            Message = "Must be 1 or more"
        };

        private static dynamic IsNotZero(int failedAttempts) => new
        {
            Condition = failedAttempts != 0,
            Message = "Must be 0 when added"
        };

        private static dynamic IsNotPending(SigningCodeStatus status) => new
        {
            Condition = status != SigningCodeStatus.Pending,
            Message = "Must be Pending when added"
        };

        private static dynamic IsNotEmpty(DateTimeOffset? attemptedDate) => new
        {
            Condition = attemptedDate is not null,
            Message = "Must be empty when added"
        };

        private static dynamic IsAlreadyUsed(SigningCodeStatus storageStatus) => new
        {
            Condition = storageStatus != SigningCodeStatus.Pending,
            Message = "Already used"
        };

        private static dynamic IsNotCounted(SigningCode signingCode, SigningCode storageSigningCode)
        {
            int newFailedAttempts =
                signingCode.Status == SigningCodeStatus.Used ? 0 : 1;

            return new
            {
                Condition = storageSigningCode.Status == SigningCodeStatus.Pending
                    && signingCode.FailedAttempts != storageSigningCode.FailedAttempts + newFailedAttempts,

                Message = "Must go up by 1 after a wrong code only"
            };
        }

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
            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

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
