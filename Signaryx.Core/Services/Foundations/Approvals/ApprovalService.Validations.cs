// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;

namespace Signaryx.Core.Services.Foundations.Approvals
{
    internal partial class ApprovalService
    {
        private static void ValidateApprovalIsNotNull(Approval approval)
        {
            if (approval is null)
            {
                throw new NullApprovalException(
                    message: "Approval is null.");
            }
        }
    }
}
