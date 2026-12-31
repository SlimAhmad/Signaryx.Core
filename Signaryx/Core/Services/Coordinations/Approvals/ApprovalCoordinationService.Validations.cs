// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Services.Coordinations.Approvals
{
    internal partial class ApprovalCoordinationService
    {
        private static void ValidateIsNotNull(object input, string name)
        {
            if (input is null)
            {
                throw new NullApprovalCoordinationException(
                    message: $"{name} is null.");
            }
        }

        private static void ValidateStampedDocumentId(Guid stampedDocumentId) =>
            Validate((Rule: IsInvalid(stampedDocumentId), Parameter: nameof(stampedDocumentId)));

        // The approver approved exactly one file, so an approval never carries over to other content.
        private static void ValidateApprovedDocument(Document document, Approval approval)
        {
            Validate(
                (Rule: IsNotSameTenant(document.TenantId, approval.TenantId),
                Parameter: nameof(Approval.TenantId)),

                (Rule: IsNotSameHash(document.Hash, approval.DocumentHash),
                Parameter: nameof(Approval.DocumentHash)));
        }

        // Checked before the approval is recorded, because the stamped version of an older one can't be stored.
        private static void ValidateIsLatestVersion(Document document, List<Document> documentVersions)
        {
            Validate(
                (Rule: IsOutdated(document, documentVersions),
                Parameter: nameof(Approval.DocumentId)));
        }

        private static dynamic IsOutdated(Document document, List<Document> documentVersions) => new
        {
            Condition = documentVersions.Any(documentVersion => documentVersion.Version > document.Version),
            Message = "Document has a newer version"
        };

        private static dynamic IsNotSameTenant(Guid documentTenantId, Guid approvalTenantId) => new
        {
            Condition = documentTenantId != approvalTenantId,
            Message = "Document belongs to another tenant"
        };

        private static dynamic IsNotSameHash(string documentHash, string approvedHash) => new
        {
            Condition = documentHash != approvedHash,
            Message = "Does not match the document"
        };

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidApprovalCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidApprovalCoordinationException.ThrowIfContainsErrors();
        }
    }
}
