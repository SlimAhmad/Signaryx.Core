// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions
{
    internal class ApprovalCoordinationValidationException : Xeption
    {
        public ApprovalCoordinationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
