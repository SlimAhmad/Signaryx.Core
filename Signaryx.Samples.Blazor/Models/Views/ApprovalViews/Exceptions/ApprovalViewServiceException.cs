// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.ApprovalViews.Exceptions
{
    public class ApprovalViewServiceException : Xeption
    {
        public ApprovalViewServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
