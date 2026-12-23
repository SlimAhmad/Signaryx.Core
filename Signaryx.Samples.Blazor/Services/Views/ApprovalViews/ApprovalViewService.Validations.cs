// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews.Exceptions;

namespace Signaryx.Samples.Blazor.Services.Views.ApprovalViews
{
    public partial class ApprovalViewService
    {
        private static void ValidateApprovalView(ApprovalView approvalView)
        {
            if (approvalView is null)
            {
                throw new InvalidApprovalViewException(message: "Approval is null.");
            }

            Validate(
                (Rule: IsInvalid(approvalView.Content, "Choose a PDF"),
                Parameter: nameof(ApprovalView.Content)),

                (Rule: IsInvalid(approvalView.ApproverName), Parameter: nameof(ApprovalView.ApproverName)),

                (Rule: IsInvalid(approvalView.SignatureImage, "Draw, type or upload a signature"),
                Parameter: nameof(ApprovalView.SignatureImage)),

                (Rule: IsNotPlaced(approvalView.PageNumber), Parameter: nameof(ApprovalView.PageNumber)));
        }

        private static dynamic IsInvalid(byte[] content, string message) => new
        {
            Condition = content is null || content.Length == 0,
            Message = message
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
