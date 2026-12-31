// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions
{
    internal class ApprovalViewServiceException : Xeption
    {
        public ApprovalViewServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
