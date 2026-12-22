// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;

namespace Signaryx.Core.Services.Foundations.Documents
{
    internal partial class DocumentService
    {
        private async ValueTask ValidateDocumentOnAddAsync(Document document)
        {
            ValidateDocumentIsNotNull(document);

            Validate(
                (Rule: IsInvalid(document.Id), Parameter: nameof(Document.Id)),
                (Rule: IsInvalid(document.TenantId), Parameter: nameof(Document.TenantId)),

                (Rule: IsInvalid(document.OriginalDocumentId),
                Parameter: nameof(Document.OriginalDocumentId)),

                (Rule: IsNotMatchingVersion(document),
                Parameter: nameof(Document.OriginalDocumentId)),

                (Rule: IsInvalidVersion(document.Version), Parameter: nameof(Document.Version)),
                (Rule: IsInvalid(document.Name), Parameter: nameof(Document.Name)),
                (Rule: IsInvalid(document.ContentType), Parameter: nameof(Document.ContentType)),
                (Rule: IsInvalid(document.FileReference), Parameter: nameof(Document.FileReference)),

                (Rule: IsLongerThan(document.Name, maxLength: 255),
                Parameter: nameof(Document.Name)),

                (Rule: IsLongerThan(document.ContentType, maxLength: 255),
                Parameter: nameof(Document.ContentType)),

                (Rule: IsLongerThan(document.FileReference, maxLength: 1024),
                Parameter: nameof(Document.FileReference)),

                (Rule: IsInvalidHash(document.Hash), Parameter: nameof(Document.Hash)),
                (Rule: IsInvalidSize(document.Size), Parameter: nameof(Document.Size)),
                (Rule: IsInvalid(document.CreatedDate), Parameter: nameof(Document.CreatedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(document.CreatedDate),
                Parameter: nameof(Document.CreatedDate)));
        }

        private static void ValidateDocumentId(Guid documentId) =>
            Validate((Rule: IsInvalid(documentId), Parameter: nameof(Document.Id)));

        private static void ValidateDocumentIsFound(Document maybeDocument, Guid documentId)
        {
            if (maybeDocument is null)
            {
                throw new NotFoundDocumentException(
                    message: $"Document with id {documentId} was not found.");
            }
        }

        private static void ValidateOriginalDocumentId(Guid originalDocumentId) =>
            Validate((Rule: IsInvalid(originalDocumentId), Parameter: nameof(Document.OriginalDocumentId)));

        private static void ValidateDocumentIsNotNull(Document document)
        {
            if (document is null)
            {
                throw new NullDocumentException(
                    message: "Document is null.");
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

        private static dynamic IsLongerThan(string text, int maxLength) => new
        {
            Condition = text?.Length > maxLength,
            Message = $"Must be {maxLength} characters or fewer"
        };

        private static dynamic IsInvalidVersion(int version) => new
        {
            Condition = version < 1,
            Message = "Must be 1 or higher"
        };

        private static dynamic IsNotMatchingVersion(Document document) => new
        {
            Condition =
                document.Id != Guid.Empty
                && document.OriginalDocumentId != Guid.Empty
                && document.Version >= 1
                && (document.OriginalDocumentId == document.Id) != (document.Version == 1),

            Message = "Must match Id for version 1 only"
        };

        private static dynamic IsInvalidSize(long size) => new
        {
            Condition = size <= 0,
            Message = "Must be greater than 0"
        };

        private static dynamic IsInvalidHash(string hash) => new
        {
            Condition = IsSha256Hash(hash) is false,
            Message = "Must be a lowercase SHA-256 hash"
        };

        private static bool IsSha256Hash(string hash) =>
            hash is { Length: 64 } && hash.All(Char.IsAsciiHexDigitLower);

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidDocumentException =
                new InvalidDocumentException(
                    message: "Document is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidDocumentException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidDocumentException.ThrowIfContainsErrors();
        }
    }
}
