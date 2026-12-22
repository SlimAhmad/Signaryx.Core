// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.Approvals.Exceptions
{
    public class ApprovalClientValidationException : Xeption
    {
        public ApprovalClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
