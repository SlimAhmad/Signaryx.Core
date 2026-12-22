// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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

        private static void ValidateSignatureIdentity(
            SignatureIdentity signatureIdentity,
            Approval approval)
        {
            Validate(
                (Rule: IsNotSame(signatureIdentity.TenantId, approval.TenantId),
                Parameter: nameof(Approval.TenantId)),

                (Rule: IsNotOwner(signatureIdentity.UserId, approval.ApproverId),
                Parameter: nameof(Approval.ApproverId)));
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
