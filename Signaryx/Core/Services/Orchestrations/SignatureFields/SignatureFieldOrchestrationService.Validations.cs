// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal partial class SignatureFieldOrchestrationService
    {
        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullSignatureFieldOrchestrationException(
                    message: "PDF content is null.");
            }
        }

        private static void ValidateSignatureFieldsAreNotNull(List<SignatureField> signatureFields)
        {
            if (signatureFields is null || signatureFields.Contains(item: null))
            {
                throw new NullSignatureFieldOrchestrationException(
                    message: "Signature fields are null.");
            }
        }

        private static void ValidateSignatureFieldsAreNotEmpty(List<SignatureField> signatureFields) =>
            Validate((Rule: IsEmpty(signatureFields), Parameter: nameof(signatureFields)));

        private static dynamic IsEmpty(List<SignatureField> signatureFields) => new
        {
            Condition = signatureFields.Count == 0,
            Message = "At least one is required"
        };

        // A repeated request finishes the first one, so it can't move, add to or leave out what was stored.
        private static void ValidateExistingSignatureFields(
            List<SignatureField> signatureFields,
            List<SignatureField> existingSignatureFields)
        {
            Validate(
                (Rule: IsNotSame(signatureFields, existingSignatureFields),
                Parameter: nameof(signatureFields)));
        }

        private static dynamic IsNotSame(
            List<SignatureField> signatureFields,
            List<SignatureField> existingSignatureFields) => new
        {
            Condition = existingSignatureFields.All(existingSignatureField =>
                signatureFields.Any(signatureField =>
                    IsSame(signatureField, existingSignatureField))) is false,

            Message = "Do not match the ones the session already has"
        };

        private static bool IsSame(SignatureField signatureField, SignatureField existingSignatureField)
        {
            return signatureField.Id == existingSignatureField.Id
                && signatureField.TenantId == existingSignatureField.TenantId
                && signatureField.ParticipantId == existingSignatureField.ParticipantId
                && signatureField.PageNumber == existingSignatureField.PageNumber
                && signatureField.Left == existingSignatureField.Left
                && signatureField.Top == existingSignatureField.Top
                && signatureField.Width == existingSignatureField.Width
                && signatureField.Height == existingSignatureField.Height;
        }

        private static void ValidateTenant(Guid tenantId, List<SignatureField> signatureFields)
        {
            Validate(
                (Rule: IsOtherTenant(tenantId, signatureFields),
                Parameter: nameof(SignatureField.TenantId)));
        }

        private static dynamic IsOtherTenant(Guid tenantId, List<SignatureField> signatureFields) => new
        {
            Condition = signatureFields.Any(signatureField => signatureField.TenantId != tenantId),
            Message = "Does not match the signature fields"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSignatureFieldOrchestrationException =
                new InvalidSignatureFieldOrchestrationException(
                    message: "Signature fields are invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSignatureFieldOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSignatureFieldOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
