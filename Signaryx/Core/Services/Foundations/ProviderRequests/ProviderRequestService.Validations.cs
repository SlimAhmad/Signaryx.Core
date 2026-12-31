// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Services.Foundations.ProviderRequests
{
    internal partial class ProviderRequestService
    {
        private async ValueTask ValidateProviderRequestOnAddAsync(ProviderRequest providerRequest)
        {
            ValidateProviderRequestIsNotNull(providerRequest);

            Validate(
                (Rule: IsInvalid(providerRequest.Id), Parameter: nameof(ProviderRequest.Id)),

                (Rule: IsInvalid(providerRequest.TenantId),
                Parameter: nameof(ProviderRequest.TenantId)),

                (Rule: IsInvalid(providerRequest.ProviderName),
                Parameter: nameof(ProviderRequest.ProviderName)),

                (Rule: IsInvalid(providerRequest.CreatedDate),
                Parameter: nameof(ProviderRequest.CreatedDate)),

                (Rule: IsLongerThan(providerRequest.ProviderName, maxLength: 100),
                Parameter: nameof(ProviderRequest.ProviderName)),

                (Rule: IsNotEmpty(providerRequest.Reference),
                Parameter: nameof(ProviderRequest.Reference)),

                (Rule: IsNotSame(providerRequest.UpdatedDate, providerRequest.CreatedDate),
                Parameter: nameof(ProviderRequest.UpdatedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(providerRequest.CreatedDate),
                Parameter: nameof(ProviderRequest.CreatedDate)));
        }

        private async ValueTask ValidateProviderRequestOnModifyAsync(ProviderRequest providerRequest)
        {
            ValidateProviderRequestIsNotNull(providerRequest);

            Validate(
                (Rule: IsInvalid(providerRequest.Id), Parameter: nameof(ProviderRequest.Id)),

                (Rule: IsLongerThan(providerRequest.Reference, maxLength: 255),
                Parameter: nameof(ProviderRequest.Reference)),

                (Rule: IsInvalid(providerRequest.UpdatedDate),
                Parameter: nameof(ProviderRequest.UpdatedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(providerRequest.UpdatedDate),
                Parameter: nameof(ProviderRequest.UpdatedDate)));
        }

        // A request is sent once, so only its reference may be filled in.
        private static void ValidateAgainstStorageProviderRequest(
            ProviderRequest providerRequest,
            ProviderRequest storageProviderRequest)
        {
            Validate(
                (Rule: IsChanged(providerRequest.TenantId, storageProviderRequest.TenantId),
                Parameter: nameof(ProviderRequest.TenantId)),

                (Rule: IsChanged(providerRequest.ProviderName, storageProviderRequest.ProviderName),
                Parameter: nameof(ProviderRequest.ProviderName)),

                (Rule: IsChanged(providerRequest.CreatedDate, storageProviderRequest.CreatedDate),
                Parameter: nameof(ProviderRequest.CreatedDate)),

                (Rule: IsAlreadySent(storageProviderRequest.Reference),
                Parameter: nameof(ProviderRequest.Reference)));
        }

        private static void ValidateProviderRequestId(Guid providerRequestId) =>
            Validate((Rule: IsInvalid(providerRequestId), Parameter: nameof(ProviderRequest.Id)));

        private static void ValidateProviderRequestIsFound(ProviderRequest maybeProviderRequest, Guid providerRequestId)
        {
            if (maybeProviderRequest is null)
            {
                throw new NotFoundProviderRequestException(
                    message: $"Provider request with id {providerRequestId} was not found.");
            }
        }

        private static void ValidateProviderRequestIsNotNull(ProviderRequest providerRequest)
        {
            if (providerRequest is null)
            {
                throw new NullProviderRequestException(
                    message: "Provider request is null.");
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

        private static dynamic IsNotEmpty(string reference) => new
        {
            Condition = reference is not null,
            Message = "Must be empty when added"
        };

        private static dynamic IsNotSame(DateTimeOffset updatedDate, DateTimeOffset createdDate) => new
        {
            Condition = updatedDate != createdDate,
            Message = $"Must be the same as {nameof(ProviderRequest.CreatedDate)}"
        };

        private static dynamic IsAlreadySent(string storageReference) => new
        {
            Condition = storageReference is not null,
            Message = "Already sent"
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
            var invalidProviderRequestException =
                new InvalidProviderRequestException(
                    message: "Provider request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidProviderRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidProviderRequestException.ThrowIfContainsErrors();
        }
    }
}
