// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;

namespace Signaryx.Core.Services.Foundations.Approvals
{
    internal partial class ApprovalService
    {
        private async ValueTask ValidateApprovalOnAddAsync(Approval approval)
        {
            ValidateApprovalIsNotNull(approval);

            Validate(
                (Rule: IsInvalid(approval.Id), Parameter: nameof(Approval.Id)),
                (Rule: IsInvalid(approval.TenantId), Parameter: nameof(Approval.TenantId)),
                (Rule: IsInvalid(approval.DocumentId), Parameter: nameof(Approval.DocumentId)),

                (Rule: IsInvalidHash(approval.DocumentHash),
                Parameter: nameof(Approval.DocumentHash)),

                (Rule: IsInvalid(approval.SignatureIdentityId),
                Parameter: nameof(Approval.SignatureIdentityId)),

                (Rule: IsInvalid(approval.ApproverId), Parameter: nameof(Approval.ApproverId)),
                (Rule: IsInvalid(approval.CreatedDate), Parameter: nameof(Approval.CreatedDate)),

                (Rule: IsLongerThan(approval.ApproverId, maxLength: 255),
                Parameter: nameof(Approval.ApproverId)));

            Validate(
                (Rule: await IsNotRecentAsync(approval.CreatedDate),
                Parameter: nameof(Approval.CreatedDate)));
        }

        private static void ValidateDocumentId(Guid documentId) =>
            Validate((Rule: IsInvalid(documentId), Parameter: nameof(Approval.DocumentId)));

        private static void ValidateApprovalIsNotNull(Approval approval)
        {
            if (approval is null)
            {
                throw new NullApprovalException(
                    message: "Approval is null.");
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

        private static dynamic IsLongerThan(string text, int maxLength) => new
        {
            Condition = text?.Length > maxLength,
            Message = $"Must be {maxLength} characters or fewer"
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
            var invalidApprovalException =
                new InvalidApprovalException(
                    message: "Approval is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidApprovalException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidApprovalException.ThrowIfContainsErrors();
        }
    }
}
