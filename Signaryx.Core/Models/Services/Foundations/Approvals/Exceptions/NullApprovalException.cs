// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions
{
    public class NullApprovalException : Xeption
    {
        public NullApprovalException(string message)
            : base(message)
        { }
    }
}
