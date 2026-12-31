// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions;

namespace Signaryx.Core.Services.Managements.ApprovedSignings
{
    internal partial class ApprovedSigningManagementService
    {
        // An approval can't be undone, so what can be checked without the stamped version is checked first.
        private static void ValidateApprovedSigning(ApprovedSigning approvedSigning)
        {
            ValidateIsNotNull(approvedSigning, name: "Approved signing");
            ValidateIsNotNull(approvedSigning.Approval, name: "Approval");
            ValidateIsNotNull(approvedSigning.Stamp, name: "PDF stamp");
            ValidateIsNotNull(approvedSigning.SigningSession, name: "Signing session");
            ValidateIsNotNull(approvedSigning.Participants, name: "Participants");
            ValidateIsNotNull(approvedSigning.SignatureFields, name: "Signature fields");
            ValidateSigningSession(approvedSigning.SigningSession, approvedSigning.Approval);
        }

        private static void ValidateIsNotNull(object input, string name)
        {
            if (input is null)
            {
                throw new NullApprovedSigningManagementException(
                    message: $"{name} is null.");
            }
        }

        private static void ValidateSigningSession(SigningSession signingSession, Approval approval)
        {
            Validate(
                (Rule: IsInvalid(signingSession.DocumentId),
                Parameter: nameof(SigningSession.DocumentId)),

                (Rule: IsNotNew(signingSession.DocumentId, approval.DocumentId),
                Parameter: nameof(SigningSession.DocumentId)),

                (Rule: IsNotSameTenant(signingSession.TenantId, approval.TenantId),
                Parameter: nameof(SigningSession.TenantId)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsNotNew(Guid stampedDocumentId, Guid approvedDocumentId) => new
        {
            Condition = stampedDocumentId == approvedDocumentId,
            Message = "Must be a new id for the stamped document"
        };

        private static dynamic IsNotSameTenant(Guid sessionTenantId, Guid approvalTenantId) => new
        {
            Condition = sessionTenantId != approvalTenantId,
            Message = "Does not match the approval"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidApprovedSigningManagementException =
                new InvalidApprovedSigningManagementException(
                    message: "Approved signing is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidApprovedSigningManagementException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidApprovedSigningManagementException.ThrowIfContainsErrors();
        }
    }
}
