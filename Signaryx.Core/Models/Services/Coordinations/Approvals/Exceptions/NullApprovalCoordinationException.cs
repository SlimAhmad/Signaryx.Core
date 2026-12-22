// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions
{
    public class NullApprovalCoordinationException : Xeption
    {
        public NullApprovalCoordinationException(string message)
            : base(message)
        { }
    }
}
