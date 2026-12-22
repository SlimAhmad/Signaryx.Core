// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions
{
    internal class ApprovalCoordinationServiceException : Xeption
    {
        public ApprovalCoordinationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
