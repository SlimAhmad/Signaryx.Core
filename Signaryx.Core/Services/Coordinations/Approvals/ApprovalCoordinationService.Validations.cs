// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
