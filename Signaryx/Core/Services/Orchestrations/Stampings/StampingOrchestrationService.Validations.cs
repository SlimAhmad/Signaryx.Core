// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.Stampings
{
    internal partial class StampingOrchestrationService
    {
        private static void ValidateIsNotNull(object input, string name)
        {
            if (input is null)
            {
                throw new NullStampingOrchestrationException(
                    message: $"{name} is null.");
            }
        }

        private async ValueTask ValidateSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            Approval approval)
        {
            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            Validate(
                (Rule: IsNotSame(signatureIdentity.TenantId, approval.TenantId),
                Parameter: nameof(Approval.TenantId)),

                (Rule: IsNotOwner(signatureIdentity.UserId, approval.ApproverId),
                Parameter: nameof(Approval.ApproverId)),

                (Rule: IsNotEffective(signatureIdentity, currentDate),
                Parameter: nameof(Approval.SignatureIdentityId)),

                (Rule: IsRevoked(signatureIdentity, currentDate),
                Parameter: nameof(Approval.SignatureIdentityId)));
        }

        private static void ValidateIsApproved(List<Approval> existingApprovals)
        {
            Validate(
                (Rule: IsNotApproved(existingApprovals),
                Parameter: nameof(Approval.DocumentId)));
        }

        private static void ValidateExistingApprovals(
            List<Approval> existingApprovals,
            Approval approval)
        {
            Validate(
                (Rule: IsApprovedDifferently(existingApprovals, approval),
                Parameter: nameof(Approval.DocumentId)));
        }

        private static dynamic IsNotSame(Guid signatureTenantId, Guid approvalTenantId) => new
        {
            Condition = signatureTenantId != approvalTenantId,
            Message = "Signature belongs to another tenant"
        };

        private static dynamic IsNotOwner(string userId, string approverId) => new
        {
            Condition = userId != approverId,
            Message = "Approver does not own the signature"
        };

        private static dynamic IsNotEffective(
            SignatureIdentity signatureIdentity,
            DateTimeOffset currentDate) => new
        {
            Condition = signatureIdentity.EffectiveDate > currentDate,
            Message = "Signature is not effective yet"
        };

        private static dynamic IsRevoked(
            SignatureIdentity signatureIdentity,
            DateTimeOffset currentDate) => new
        {
            Condition = signatureIdentity.RevokedDate <= currentDate,
            Message = "Signature is revoked"
        };

        private static dynamic IsNotApproved(List<Approval> existingApprovals) => new
        {
            Condition = existingApprovals.Count == 0,
            Message = "Document is not approved"
        };

        private static dynamic IsApprovedDifferently(
            List<Approval> existingApprovals,
            Approval approval) => new
        {
            Condition = existingApprovals.Any(existingApproval =>
                existingApproval.TenantId != approval.TenantId
                || existingApproval.DocumentHash != approval.DocumentHash
                || existingApproval.SignatureIdentityId != approval.SignatureIdentityId
                || existingApproval.ApproverId != approval.ApproverId),

            Message = "Document is already approved with other details"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidStampingOrchestrationException =
                new InvalidStampingOrchestrationException(
                    message: "Approval is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidStampingOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidStampingOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
