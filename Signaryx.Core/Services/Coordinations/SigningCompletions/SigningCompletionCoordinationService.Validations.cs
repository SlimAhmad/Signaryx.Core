// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Services.Coordinations.SigningCompletions
{
    internal partial class SigningCompletionCoordinationService
    {
        private static void ValidateIsCompleted(SigningSession signingSession)
        {
            Validate(
                (Rule: IsNotCompleted(signingSession.Status),
                Parameter: nameof(SigningSession.Status)),

                (Rule: IsHandledByProvider(signingSession.ProviderName),
                Parameter: nameof(SigningSession.ProviderName)));
        }

        // The provider makes the signed document itself.
        private static dynamic IsHandledByProvider(string providerName) => new
        {
            Condition = providerName is not null,
            Message = $"Signing session is handled by {providerName}"
        };

        private static dynamic IsNotCompleted(SigningSessionStatus status) => new
        {
            Condition = status is not SigningSessionStatus.Completed,
            Message = "Signing session is not completed"
        };

        // The signatures belong to exactly the file that people signed.
        private static void ValidateDocument(Document document, SigningSession signingSession)
        {
            Validate(
                (Rule: IsNotSameTenant(document.TenantId, signingSession.TenantId),
                Parameter: nameof(SigningSession.TenantId)),

                (Rule: IsNotSameHash(document.Hash, signingSession.DocumentHash),
                Parameter: nameof(SigningSession.DocumentHash)));
        }

        private static dynamic IsNotSameTenant(Guid documentTenantId, Guid sessionTenantId) => new
        {
            Condition = documentTenantId != sessionTenantId,
            Message = "Document belongs to another tenant"
        };

        private static dynamic IsNotSameHash(string documentHash, string sessionDocumentHash) => new
        {
            Condition = documentHash != sessionDocumentHash,
            Message = "Does not match the document"
        };

        private static void ValidateSignatureFieldsAreSigned(List<SignatureField> signatureFields)
        {
            Validate(
                (Rule: IsNotSigned(signatureFields),
                Parameter: nameof(SignatureField.SignedDate)));
        }

        private static dynamic IsNotSigned(List<SignatureField> signatureFields) => new
        {
            Condition = signatureFields.Any(signatureField => signatureField.SignedDate is null),
            Message = "Signature is missing, repeat the signing of its participant"
        };

        private static void ValidateTenant(Document document, Guid tenantId)
        {
            Validate(
                (Rule: IsNotSameTenant(document.TenantId, tenantId),
                Parameter: nameof(Document.TenantId)));
        }

        private static void ValidateIsSigned(Document document)
        {
            Validate(
                (Rule: IsNotSigned(document.SigningSessionId),
                Parameter: nameof(Document.SigningSessionId)));
        }

        private static dynamic IsNotSigned(Guid? signingSessionId) => new
        {
            Condition = signingSessionId is null,
            Message = "Document is not a signed document"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningCompletionCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningCompletionCoordinationException.ThrowIfContainsErrors();
        }
    }
}
