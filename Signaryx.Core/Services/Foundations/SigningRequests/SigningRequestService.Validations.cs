// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Services.Foundations.SigningRequests
{
    internal partial class SigningRequestService
    {
        private static void ValidateSigningRequestIsNotNull(SigningRequest signingRequest)
        {
            if (signingRequest is null)
            {
                throw new NullSigningRequestException(
                    message: "Signing request is null.");
            }
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullSigningRequestException(
                    message: "Content is null.");
            }
        }

        private static void ValidateSigningRequest(SigningRequest signingRequest)
        {
            ValidateSigningRequestIsNotNull(signingRequest);

            Validate(
                (Rule: IsInvalid(signingRequest.TenantId),
                Parameter: nameof(SigningRequest.TenantId)),

                (Rule: IsInvalid(signingRequest.SigningSessionId),
                Parameter: nameof(SigningRequest.SigningSessionId)),

                (Rule: IsInvalid(signingRequest.DocumentName),
                Parameter: nameof(SigningRequest.DocumentName)),

                (Rule: IsInvalid(signingRequest.Signers),
                Parameter: nameof(SigningRequest.Signers)));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static dynamic IsInvalid(List<SigningRequestSigner> signers) => new
        {
            Condition = signers is null || signers.Count == 0,
            Message = "At least one is required"
        };

        private static void ValidateSigners(List<SigningRequestSigner> signers)
        {
            Validate(signers.SelectMany(signer =>
                new (dynamic Rule, string Parameter)[]
                {
                    (Rule: IsInvalid(signer.ParticipantId), Parameter: nameof(SigningRequestSigner.ParticipantId)),
                    (Rule: IsInvalid(signer.Name), Parameter: nameof(SigningRequestSigner.Name)),
                    (Rule: IsInvalid(signer.Email), Parameter: nameof(SigningRequestSigner.Email)),
                    (Rule: IsInvalid(signer.Fields), Parameter: nameof(SigningRequestSigner.Fields))
                }).ToArray());
        }

        private static dynamic IsInvalid(List<SigningRequestField> fields) => new
        {
            Condition = fields is null || fields.Count == 0,
            Message = "At least one is required"
        };

        private static void ValidateReference(Guid tenantId, string reference)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(SigningRequest.TenantId)),
                (Rule: IsInvalid(reference), Parameter: nameof(reference)));
        }

        private static void ValidateSigner(Guid tenantId, string reference, Guid participantId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(SigningRequest.TenantId)),
                (Rule: IsInvalid(reference), Parameter: nameof(reference)),
                (Rule: IsInvalid(participantId), Parameter: nameof(participantId)));
        }

        private static void ValidateSigningWebhookIsNotNull(SigningWebhook signingWebhook)
        {
            if (signingWebhook is null)
            {
                throw new NullSigningRequestException(
                    message: "Signing webhook is null.");
            }
        }

        private static void ValidateSigningWebhook(Guid tenantId, SigningWebhook signingWebhook)
        {
            ValidateSigningWebhookIsNotNull(signingWebhook);

            Validate(
                (Rule: IsInvalid(tenantId), Parameter: nameof(SigningRequest.TenantId)),
                (Rule: IsInvalid(signingWebhook.Body), Parameter: nameof(SigningWebhook.Body)),
                (Rule: IsInvalid(signingWebhook.Headers), Parameter: nameof(SigningWebhook.Headers)));
        }

        private static dynamic IsInvalid(Dictionary<string, string> headers) => new
        {
            Condition = headers is null,
            Message = "Required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningRequestException =
                new InvalidSigningRequestException(
                    message: "Signing request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningRequestException.ThrowIfContainsErrors();
        }
    }
}
