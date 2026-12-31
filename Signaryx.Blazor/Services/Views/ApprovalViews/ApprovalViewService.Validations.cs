// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Blazor.Services.Views.ApprovalViews
{
    internal partial class ApprovalViewService
    {
        private static void ValidateApprovalView(ApprovalView approvalView)
        {
            if (approvalView is null)
            {
                throw new InvalidApprovalViewException(message: "Approval is null.");
            }

            Validate(
                (Rule: IsInvalid(approvalView.TenantId), Parameter: nameof(ApprovalView.TenantId)),
                (Rule: IsInvalid(approvalView.DocumentId), Parameter: nameof(ApprovalView.DocumentId)));
        }

        private static void ValidateApprovalViewOnApprove(ApprovalView approvalView)
        {
            ValidateApprovalView(approvalView);

            Validate(
                (Rule: IsInvalid(approvalView.SignatureIdentityId),
                Parameter: nameof(ApprovalView.SignatureIdentityId)),

                (Rule: IsInvalid(approvalView.ApproverId), Parameter: nameof(ApprovalView.ApproverId)),
                (Rule: IsNotPlaced(approvalView.PageNumber), Parameter: "Signature"));
        }

        private static void ValidateDocument(Document document, ApprovalView approvalView)
        {
            if (document.TenantId != approvalView.TenantId)
            {
                throw new InvalidApprovalViewException(message: "Document is not found.");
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

        private static dynamic IsNotPlaced(int pageNumber) => new
        {
            Condition = pageNumber < 1,
            Message = "Click the page where the signature goes"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidApprovalViewException =
                new InvalidApprovalViewException(
                    message: "Approval is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidApprovalViewException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidApprovalViewException.ThrowIfContainsErrors();
        }
    }
}
