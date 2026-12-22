// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions
{
    internal class ApprovalDependencyValidationException : Xeption
    {
        public ApprovalDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
