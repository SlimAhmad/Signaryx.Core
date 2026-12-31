// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.Documents
{
    internal partial class DocumentOrchestrationService
    {
        private static void ValidateDocumentOnAdd(Document document, Stream content)
        {
            ValidateDocumentIsNotNull(document);
            ValidateContentIsNotNull(content);

            Validate(
                (Rule: IsInvalid(document.Id), Parameter: nameof(Document.Id)),
                (Rule: IsInvalid(document.TenantId), Parameter: nameof(Document.TenantId)),
                (Rule: IsNotSeekable(content), Parameter: nameof(Stream.CanSeek)));
        }

        private static void ValidateDocumentId(Guid documentId) =>
            Validate((Rule: IsInvalid(documentId), Parameter: nameof(Document.Id)));

        private static void ValidateOriginalDocumentId(Guid originalDocumentId) =>
            Validate((Rule: IsInvalid(originalDocumentId), Parameter: nameof(Document.OriginalDocumentId)));

        // A document of another tenant answers the same as a missing one, so its existence stays private.
        private static void ValidateOriginalDocumentIsFound(Document document, List<Document> documentVersions)
        {
            Validate(
                (Rule: IsNotFound(document.TenantId, documentVersions),
                Parameter: nameof(Document.OriginalDocumentId)));
        }

        private static dynamic IsNotFound(Guid tenantId, List<Document> documentVersions) => new
        {
            Condition =
                documentVersions.Count == 0
                || documentVersions.Any(documentVersion => documentVersion.TenantId != tenantId),

            Message = "Document was not found"
        };

        // A gap could use up the highest version and block every later one.
        private static void ValidateVersionIsNext(Document document, List<Document> documentVersions)
        {
            int nextVersion =
                documentVersions.Max(documentVersion => documentVersion.Version) + 1;

            Validate((Rule: IsNotNext(document.Version, nextVersion), Parameter: nameof(Document.Version)));
        }

        private static dynamic IsNotNext(int version, int nextVersion) => new
        {
            Condition = version != nextVersion,
            Message = $"Must be {nextVersion}"
        };

        private static void ValidateDocumentIsNotNull(Document document)
        {
            if (document is null)
            {
                throw new NullDocumentOrchestrationException(
                    message: "Document is null.");
            }
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullDocumentOrchestrationContentException(
                    message: "Document content is null.");
            }
        }

        private static void ValidateContentIsUnchanged(Document document, string contentHash) =>
            Validate((Rule: IsNotSameHash(document.Hash, contentHash), Parameter: nameof(Document.Hash)));

        private static dynamic IsNotSameHash(string documentHash, string contentHash) => new
        {
            Condition = documentHash != contentHash,
            Message = "Does not match the stored content"
        };

        private static void ValidateAgainstExistingDocument(
            Document document,
            string contentHash,
            Document existingDocument)
        {
            Validate(
                (Rule: IsNotSameTenant(document.TenantId, existingDocument.TenantId),
                Parameter: nameof(Document.TenantId)),

                (Rule: IsNotSameHash(existingDocument.Hash, contentHash), Parameter: nameof(Document.Hash)));
        }

        private static dynamic IsNotSameTenant(Guid tenantId, Guid existingTenantId) => new
        {
            Condition = tenantId != existingTenantId,
            Message = "Does not match the existing document"
        };

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        // The content is read twice: once for its hash and once to save it.
        private static dynamic IsNotSeekable(Stream content) => new
        {
            Condition = content.CanSeek is false,
            Message = "Stream must be seekable"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidDocumentOrchestrationException =
                new InvalidDocumentOrchestrationException(
                    message: "Document is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidDocumentOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidDocumentOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
