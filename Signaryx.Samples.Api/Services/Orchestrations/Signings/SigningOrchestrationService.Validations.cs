// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions;

namespace Signaryx.Samples.Api.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationService
    {
        private static void ValidateSigningSubmission(SigningSubmission signingSubmission)
        {
            if (signingSubmission is null)
            {
                throw new NullSigningOrchestrationException(
                    message: "Signing submission is null.");
            }

            Validate(
                (Rule: IsInvalid(signingSubmission.TenantId), Parameter: nameof(SigningSubmission.TenantId)),
                (Rule: IsInvalid(signingSubmission.ActorId), Parameter: nameof(SigningSubmission.ActorId)),
                (Rule: IsInvalid(signingSubmission.DocumentName), Parameter: nameof(SigningSubmission.DocumentName)),
                (Rule: IsInvalid(signingSubmission.Content), Parameter: nameof(SigningSubmission.Content)),
                (Rule: IsInvalid(signingSubmission.Signers), Parameter: nameof(SigningSubmission.Signers)));
        }

        private static void ValidateSigningId(Guid tenantId, Guid signingId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)),
                (Rule: IsInvalid(signingId), Parameter: nameof(signingId)));
        }

        private static void ValidateSigningWebhook(Guid tenantId, SigningWebhook signingWebhook)
        {
            if (signingWebhook is null)
            {
                throw new NullSigningOrchestrationException(
                    message: "Signing webhook is null.");
            }

            Validate((Rule: IsInvalid(tenantId), Parameter: nameof(tenantId)));
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(Stream content) => new
        {
            Condition = content is null,
            Message = "File is required"
        };

        private static dynamic IsInvalid(List<Signer> signers) => new
        {
            Condition = signers is null || signers.Count == 0 || signers.Contains(item: null),
            Message = "At least one signer is required"
        };

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningOrchestrationException =
                new InvalidSigningOrchestrationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
