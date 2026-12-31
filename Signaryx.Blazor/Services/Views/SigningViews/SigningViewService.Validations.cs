// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Blazor.Models.Views.SigningViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.SigningViews
{
    internal partial class SigningViewService
    {
        private static void ValidateSigningAction(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new InvalidSigningViewException(message: "Signing is null.");
            }

            Validate(
                (Rule: IsInvalid(signingAction.TenantId), Parameter: nameof(SigningAction.TenantId)),

                (Rule: IsInvalid(signingAction.SigningSessionId),
                Parameter: nameof(SigningAction.SigningSessionId)),

                (Rule: IsInvalid(signingAction.ParticipantId.GetValueOrDefault()),
                Parameter: nameof(SigningAction.ParticipantId)));
        }

        private static void ValidateCode(string code) =>
            Validate((Rule: IsInvalid(code, "Enter the code"), Parameter: "Code"));

        private static void ValidateSignatureImage(byte[] signatureImage) =>
            Validate((Rule: IsInvalid(signatureImage), Parameter: "Signature"));

        private static void ValidateDeclineReason(string declineReason) =>
            Validate((Rule: IsInvalid(declineReason, "Say why you decline"), Parameter: "Reason"));

        private static void ValidateSignerExists(Participant signer)
        {
            if (signer is null)
            {
                throw new InvalidSigningViewException(message: "This person isn't asked to sign the document.");
            }
        }

        private static void ValidateIsOpenToRead(SigningSession signingSession)
        {
            if (IsOpenToRead(signingSession) is false)
            {
                throw new InvalidSigningViewException(message: "The document isn't open for reading.");
            }
        }

        private static void ValidateDocument(Document document, SigningSession signingSession)
        {
            if (document.TenantId != signingSession.TenantId)
            {
                throw new InvalidSigningViewException(message: "Document is not found.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text, string message) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = message
        };

        private static dynamic IsInvalid(byte[] signatureImage) => new
        {
            Condition = signatureImage is null || signatureImage.Length == 0,
            Message = "Draw, type or upload your signature"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSigningViewException =
                new InvalidSigningViewException(
                    message: "Signing is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSigningViewException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSigningViewException.ThrowIfContainsErrors();
        }
    }
}
