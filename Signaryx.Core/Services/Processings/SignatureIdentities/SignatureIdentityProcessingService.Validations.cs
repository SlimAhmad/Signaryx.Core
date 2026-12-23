// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Services.Processings.SignatureIdentities
{
    internal partial class SignatureIdentityProcessingService
    {
        private static void ValidateOnRevoke(Guid tenantId, Guid signatureIdentityId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(SignatureIdentity.TenantId)),
                (Rule: IsInvalid(signatureIdentityId), Parameter: nameof(SignatureIdentity.Id)));
        }

        private static void ValidateTenant(SignatureIdentity signatureIdentity, Guid tenantId)
        {
            Validate(
                (Rule: IsNotSameTenant(signatureIdentity.TenantId, tenantId),
                Parameter: nameof(SignatureIdentity.TenantId)));
        }

        private static dynamic IsNotSameTenant(Guid identityTenantId, Guid tenantId) => new
        {
            Condition = identityTenantId != tenantId,
            Message = "Signature identity belongs to another tenant"
        };

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSignatureIdentityProcessingException =
                new InvalidSignatureIdentityProcessingException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSignatureIdentityProcessingException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSignatureIdentityProcessingException.ThrowIfContainsErrors();
        }
    }
}
