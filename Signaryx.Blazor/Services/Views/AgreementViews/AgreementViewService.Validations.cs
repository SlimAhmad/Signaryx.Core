// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Blazor.Models.Views.AgreementViews.Exceptions;

namespace Signaryx.Blazor.Services.Views.AgreementViews
{
    internal partial class AgreementViewService
    {
        private static void ValidateAgreementView(AgreementView agreementView)
        {
            if (agreementView is null)
            {
                throw new InvalidAgreementViewException(message: "Agreement is null.");
            }

            Validate(
                (Rule: IsInvalid(agreementView.TenantId), Parameter: nameof(AgreementView.TenantId)),
                (Rule: IsInvalid(agreementView.SenderId), Parameter: nameof(AgreementView.SenderId)),
                (Rule: IsInvalid(agreementView.DaysToSign), Parameter: nameof(AgreementView.DaysToSign)),
                (Rule: IsInvalid(agreementView.Content), Parameter: nameof(AgreementView.Content)),
                (Rule: IsInvalid(agreementView.DocumentName), Parameter: nameof(AgreementView.DocumentName)),
                (Rule: IsInvalid(agreementView.Signers), Parameter: nameof(AgreementView.Signers)));

            Validate(agreementView.Signers.SelectMany(CreateSignerRules).ToArray());
        }

        private static IEnumerable<(dynamic Rule, string Parameter)> CreateSignerRules(
            SignerView signerView,
            int index)
        {
            string signer = $"Signer {index + 1}";

            return
            [
                (Rule: IsInvalid(signerView.Name), Parameter: $"{signer} name"),
                (Rule: IsInvalid(signerView.Email), Parameter: $"{signer} email"),
                (Rule: IsNotPlaced(signerView.PageNumber), Parameter: $"{signer} signature")
            ];
        }

        private static dynamic IsInvalid(Guid tenantId) => new
        {
            Condition = tenantId == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(int daysToSign) => new
        {
            Condition = daysToSign < 1,
            Message = "Give people at least one day"
        };

        private static dynamic IsInvalid(byte[] content) => new
        {
            Condition = content is null || content.Length == 0,
            Message = "Choose a PDF"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static dynamic IsInvalid(List<SignerView> signers) => new
        {
            Condition = signers is null || signers.Count == 0,
            Message = "Add at least one signer"
        };

        private static dynamic IsNotPlaced(int pageNumber) => new
        {
            Condition = pageNumber < 1,
            Message = "Click the page where they sign"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidAgreementViewException =
                new InvalidAgreementViewException(
                    message: "Agreement is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidAgreementViewException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidAgreementViewException.ThrowIfContainsErrors();
        }
    }
}
