// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal partial class SigningSessionProcessingService
    {
        private static void ValidateSigningSessionIsNotNull(SigningSession signingSession)
        {
            if (signingSession is null)
            {
                throw new NullSigningSessionProcessingException(
                    message: "Signing session is null.");
            }
        }

        private static void ValidateAgainstExistingSigningSession(
            SigningSession signingSession,
            SigningSession existingSigningSession)
        {
            Validate(
                (Rule: IsDifferent(signingSession.TenantId, existingSigningSession.TenantId),
                Parameter: nameof(SigningSession.TenantId)),

                (Rule: IsDifferent(signingSession.DocumentId, existingSigningSession.DocumentId),
                Parameter: nameof(SigningSession.DocumentId)),

                (Rule: IsDifferent(signingSession.DocumentHash, existingSigningSession.DocumentHash),
                Parameter: nameof(SigningSession.DocumentHash)),

                (Rule: IsDifferent(signingSession.ExpirationDate, existingSigningSession.ExpirationDate),
                Parameter: nameof(SigningSession.ExpirationDate)),

                (Rule: IsDifferent(signingSession.ProviderName, existingSigningSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)),

                (Rule: IsDifferent(signingSession.CreatedBy, existingSigningSession.CreatedBy),
                Parameter: nameof(SigningSession.CreatedBy)));
        }

        private static dynamic IsDifferent<T>(T value, T existingValue) => new
        {
            Condition = EqualityComparer<T>.Default.Equals(value, existingValue) is false,
            Message = "Does not match the existing signing session"
        };

        // A database may keep a date less precisely than it was given.
        private static dynamic IsDifferent(DateTimeOffset? date, DateTimeOffset? existingDate) => new
        {
            Condition = date.HasValue != existingDate.HasValue
                || (date - existingDate)?.Duration() > TimeSpan.FromMilliseconds(1),

            Message = "Does not match the existing signing session"
        };

        private static void ValidateSigningSessionId(Guid signingSessionId) =>
            Validate((Rule: IsInvalid(signingSessionId), Parameter: nameof(SigningSession.Id)));

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void ValidateStatusChange(
            SigningSessionStatus currentStatus,
            SigningSessionStatus newStatus)
        {
            Validate(
                (Rule: IsNotAllowed(currentStatus, newStatus),
                Parameter: nameof(SigningSession.Status)));
        }

        private static dynamic IsNotAllowed(
            SigningSessionStatus currentStatus,
            SigningSessionStatus newStatus) => new
        {
            Condition = IsAllowed(currentStatus, newStatus) is false,
            Message = $"Cannot change from {currentStatus} to {newStatus}"
        };

        // Completed, Declined, Expired and Cancelled are final.
        private static bool IsAllowed(
            SigningSessionStatus currentStatus,
            SigningSessionStatus newStatus)
        {
            return (currentStatus, newStatus) switch
            {
                (SigningSessionStatus.Created, SigningSessionStatus.InProgress) => true,
                (SigningSessionStatus.Created, SigningSessionStatus.Expired) => true,
                (SigningSessionStatus.Created, SigningSessionStatus.Cancelled) => true,
                (SigningSessionStatus.InProgress, SigningSessionStatus.Completed) => true,
                (SigningSessionStatus.InProgress, SigningSessionStatus.Declined) => true,
                (SigningSessionStatus.InProgress, SigningSessionStatus.Expired) => true,
                (SigningSessionStatus.InProgress, SigningSessionStatus.Cancelled) => true,
                _ => false
            };
        }

        private static void ValidateTenantId(Guid tenantId) =>
            Validate((Rule: IsInvalid(tenantId), Parameter: nameof(SigningSession.TenantId)));

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningSessionProcessingException =
                new InvalidSigningSessionProcessingException(
                    message: "Signing session is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningSessionProcessingException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningSessionProcessingException.ThrowIfContainsErrors();
        }
    }
}
