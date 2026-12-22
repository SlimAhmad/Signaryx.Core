// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
