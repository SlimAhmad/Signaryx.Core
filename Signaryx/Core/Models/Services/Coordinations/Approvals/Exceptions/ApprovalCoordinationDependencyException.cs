// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions
{
    internal class ApprovalCoordinationDependencyException : Xeption
    {
        public ApprovalCoordinationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
