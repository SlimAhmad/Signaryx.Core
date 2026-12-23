// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Samples.Blazor.Models.Views.SigningViews;
using Signaryx.Samples.Blazor.Models.Views.SigningViews.Exceptions;

namespace Signaryx.Samples.Blazor.Services.Views.SigningViews
{
    public partial class SigningViewService
    {
        private static void ValidateSigningView(SigningView signingView)
        {
            if (signingView is null)
            {
                throw new InvalidSigningViewException(message: "Signing is null.");
            }
        }

        private static void ValidateSigningViewOnConfirm(SigningView signingView)
        {
            ValidateSigningView(signingView);
            Validate((Rule: IsInvalid(signingView.Code, "Enter the code"), Parameter: nameof(SigningView.Code)));
        }

        private static void ValidateSigningViewOnSign(SigningView signingView)
        {
            ValidateSigningView(signingView);

            Validate(
                (Rule: IsInvalid(signingView.SignatureImage), Parameter: nameof(SigningView.SignatureImage)));
        }

        private static void ValidateSigningViewOnDecline(SigningView signingView)
        {
            ValidateSigningView(signingView);

            Validate(
                (Rule: IsInvalid(signingView.DeclineReason, "Say why you decline"),
                Parameter: nameof(SigningView.DeclineReason)));
        }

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
