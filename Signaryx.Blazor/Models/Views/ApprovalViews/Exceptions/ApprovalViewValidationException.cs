// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions
{
    internal class ApprovalViewValidationException : Xeption
    {
        public ApprovalViewValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
