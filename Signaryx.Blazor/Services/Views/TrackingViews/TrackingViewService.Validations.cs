// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Blazor.Models.Views.TrackingViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.TrackingViews
{
    internal partial class TrackingViewService
    {
        private static void ValidateSigningAction(SigningAction signingAction)
        {
            if (signingAction is null)
            {
                throw new InvalidTrackingViewException(message: "Agreement is null.");
            }

            Validate(
                (Rule: IsInvalid(signingAction.TenantId), Parameter: nameof(SigningAction.TenantId)),

                (Rule: IsInvalid(signingAction.SigningSessionId),
                Parameter: nameof(SigningAction.SigningSessionId)));
        }

        private static void ValidateSigningActionOnCancel(SigningAction signingAction)
        {
            ValidateSigningAction(signingAction);
            Validate((Rule: IsInvalid(signingAction.ActorId), Parameter: nameof(SigningAction.ActorId)));
        }

        private static void ValidateDocument(Document document, SigningSession signingSession)
        {
            if (document.TenantId != signingSession.TenantId)
            {
                throw new InvalidTrackingViewException(message: "Document is not found.");
            }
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

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidTrackingViewException =
                new InvalidTrackingViewException(
                    message: "Tracking is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidTrackingViewException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidTrackingViewException.ThrowIfContainsErrors();
        }
    }
}
