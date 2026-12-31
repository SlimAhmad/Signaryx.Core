// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions;

namespace Signaryx.Blazor.Services.Views.SavedSignatureViews
{
    internal partial class SavedSignatureViewService
    {
        private static void ValidateSavedSignatureView(SavedSignatureView savedSignatureView)
        {
            if (savedSignatureView is null)
            {
                throw new InvalidSavedSignatureViewException(message: "Saved signature is null.");
            }

            Validate(
                (Rule: IsInvalid(savedSignatureView.TenantId), Parameter: nameof(SavedSignatureView.TenantId)),
                (Rule: IsInvalid(savedSignatureView.UserId), Parameter: nameof(SavedSignatureView.UserId)),
                (Rule: IsInvalid(savedSignatureView.Name), Parameter: nameof(SavedSignatureView.Name)),
                (Rule: IsInvalid(savedSignatureView.Image), Parameter: "Signature"));
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static dynamic IsInvalid(byte[] image) => new
        {
            Condition = image is null || image.Length == 0,
            Message = "Draw, type or upload a signature"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSavedSignatureViewException =
                new InvalidSavedSignatureViewException(
                    message: "Saved signature is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSavedSignatureViewException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSavedSignatureViewException.ThrowIfContainsErrors();
        }
    }
}
