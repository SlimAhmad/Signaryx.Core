// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions
{
    public class InvalidApprovalException : Xeption
    {
        public InvalidApprovalException(string message)
            : base(message)
        { }
    }
}
