// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningSessions
{
    internal partial class SigningSessionService
    {
        private async ValueTask ValidateSigningSessionOnAddAsync(SigningSession signingSession)
        {
            ValidateSigningSessionIsNotNull(signingSession);

            Validate(
                (Rule: IsInvalid(signingSession.Id), Parameter: nameof(SigningSession.Id)),

                (Rule: IsInvalid(signingSession.TenantId),
                Parameter: nameof(SigningSession.TenantId)),

                (Rule: IsInvalid(signingSession.DocumentId),
                Parameter: nameof(SigningSession.DocumentId)),

                (Rule: IsInvalidHash(signingSession.DocumentHash),
                Parameter: nameof(SigningSession.DocumentHash)),

                (Rule: IsInvalid(signingSession.CreatedBy),
                Parameter: nameof(SigningSession.CreatedBy)),

                (Rule: IsInvalid(signingSession.CreatedDate),
                Parameter: nameof(SigningSession.CreatedDate)),

                (Rule: IsInvalid(signingSession.UpdatedDate),
                Parameter: nameof(SigningSession.UpdatedDate)),

                (Rule: IsBlank(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)),

                (Rule: IsLongerThan(signingSession.ProviderName, maxLength: 100),
                Parameter: nameof(SigningSession.ProviderName)),

                (Rule: IsLongerThan(signingSession.CreatedBy, maxLength: 255),
                Parameter: nameof(SigningSession.CreatedBy)),

                (Rule: IsNotCreated(signingSession.Status),
                Parameter: nameof(SigningSession.Status)),

                (Rule: IsNotAfter(signingSession.ExpirationDate, signingSession.CreatedDate),
                Parameter: nameof(SigningSession.ExpirationDate)),

                (Rule: IsNotSame(signingSession.UpdatedDate, signingSession.CreatedDate),
                Parameter: nameof(SigningSession.UpdatedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signingSession.CreatedDate),
                Parameter: nameof(SigningSession.CreatedDate)));
        }

        private async ValueTask ValidateSigningSessionOnModifyAsync(SigningSession signingSession)
        {
            ValidateSigningSessionIsNotNull(signingSession);

            Validate(
                (Rule: IsInvalid(signingSession.Id), Parameter: nameof(SigningSession.Id)),

                (Rule: IsInvalid(signingSession.UpdatedDate),
                Parameter: nameof(SigningSession.UpdatedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(signingSession.UpdatedDate),
                Parameter: nameof(SigningSession.UpdatedDate)));
        }

        // Signers agreed to these details, so only the status may ever change.
        private static void ValidateAgainstStorageSigningSession(
            SigningSession signingSession,
            SigningSession storageSigningSession)
        {
            Validate(
                (Rule: IsChanged(signingSession.TenantId, storageSigningSession.TenantId),
                Parameter: nameof(SigningSession.TenantId)),

                (Rule: IsChanged(signingSession.DocumentId, storageSigningSession.DocumentId),
                Parameter: nameof(SigningSession.DocumentId)),

                (Rule: IsChanged(signingSession.DocumentHash, storageSigningSession.DocumentHash),
                Parameter: nameof(SigningSession.DocumentHash)),

                (Rule: IsChanged(signingSession.ExpirationDate, storageSigningSession.ExpirationDate),
                Parameter: nameof(SigningSession.ExpirationDate)),

                (Rule: IsChanged(signingSession.ProviderName, storageSigningSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)),

                (Rule: IsChanged(signingSession.CreatedBy, storageSigningSession.CreatedBy),
                Parameter: nameof(SigningSession.CreatedBy)),

                (Rule: IsChanged(signingSession.CreatedDate, storageSigningSession.CreatedDate),
                Parameter: nameof(SigningSession.CreatedDate)));
        }

        private static void ValidateSigningSessionId(Guid signingSessionId) =>
            Validate((Rule: IsInvalid(signingSessionId), Parameter: nameof(SigningSession.Id)));

        private static void ValidateSigningSessionIsFound(SigningSession maybeSigningSession, Guid signingSessionId)
        {
            if (maybeSigningSession is null)
            {
                throw new NotFoundSigningSessionException(
                    message: $"Signing session with id {signingSessionId} was not found.");
            }
        }

        private static void ValidateTenantId(Guid tenantId) =>
            Validate((Rule: IsInvalid(tenantId), Parameter: nameof(SigningSession.TenantId)));

        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionException(
                    message: "Signing session is null.");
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

        private static dynamic IsInvalidHash(string hash) => new
        {
            Condition = IsSha256Hash(hash) is false,
            Message = "Must be a lowercase SHA-256 hash"
        };

        private static bool IsSha256Hash(string hash) =>
            hash is { Length: 64 } && hash.All(Char.IsAsciiHexDigitLower);

        private static dynamic IsBlank(string text) => new
        {
            Condition = text is not null && String.IsNullOrWhiteSpace(text),
            Message = "Must be null or the name of a provider"
        };

        private static dynamic IsLongerThan(string text, int maxLength) => new
        {
            Condition = text?.Length > maxLength,
            Message = $"Must be {maxLength} characters or fewer"
        };

        private static dynamic IsNotCreated(SigningSessionStatus status) => new
        {
            Condition = status != SigningSessionStatus.Created,
            Message = "Must be Created when added"
        };

        private static dynamic IsNotAfter(DateTimeOffset? expirationDate, DateTimeOffset createdDate) => new
        {
            Condition = expirationDate <= createdDate,
            Message = $"Must be after {nameof(SigningSession.CreatedDate)}"
        };

        private static dynamic IsNotSame(DateTimeOffset updatedDate, DateTimeOffset createdDate) => new
        {
            Condition = updatedDate != createdDate,
            Message = $"Must be the same as {nameof(SigningSession.CreatedDate)}"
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
            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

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
