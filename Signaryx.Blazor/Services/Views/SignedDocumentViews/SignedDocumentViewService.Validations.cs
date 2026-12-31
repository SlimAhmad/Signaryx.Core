// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Blazor.Models.Views.SignedDocumentViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.SignedDocumentViews
{
    internal partial class SignedDocumentViewService
    {
        private static void ValidateIds(Guid tenantId, Guid signingSessionId)
        {
            Validate(
                (Rule: IsInvalid(tenantId), Parameter: "TenantId"),
                (Rule: IsInvalid(signingSessionId), Parameter: "SigningSessionId"));
        }

        private static void ValidateIsCompleted(SigningSession signingSession)
        {
            if (signingSession.Status != SigningSessionStatus.Completed)
            {
                throw new InvalidSignedDocumentViewException(message: "Not everyone signed yet.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidSignedDocumentViewException =
                new InvalidSignedDocumentViewException(
                    message: "Signed document is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidSignedDocumentViewException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidSignedDocumentViewException.ThrowIfContainsErrors();
        }
    }
}
