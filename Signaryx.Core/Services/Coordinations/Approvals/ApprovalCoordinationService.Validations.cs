// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;

namespace Signaryx.Core.Services.Coordinations.Approvals
{
    internal partial class ApprovalCoordinationService
    {
        private static void ValidateIsNotNull(object input, string name)
        {
            if (input is null)
            {
                throw new NullApprovalCoordinationException(
                    message: $"{name} is null.");
            }
        }

        private static void ValidateStampedDocumentId(Guid stampedDocumentId) =>
            Validate((Rule: IsInvalid(stampedDocumentId), Parameter: nameof(stampedDocumentId)));

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidApprovalCoordinationException =
                new InvalidApprovalCoordinationException(
                    message: "Approval is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidApprovalCoordinationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidApprovalCoordinationException.ThrowIfContainsErrors();
        }
    }
}
