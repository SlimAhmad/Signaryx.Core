// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions
{
    public class InvalidApprovalCoordinationException : Xeption
    {
        public InvalidApprovalCoordinationException(string message)
            : base(message)
        { }
    }
}
