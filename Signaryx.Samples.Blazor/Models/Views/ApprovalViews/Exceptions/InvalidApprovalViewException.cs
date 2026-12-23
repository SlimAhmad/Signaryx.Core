// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.ApprovalViews.Exceptions
{
    public class InvalidApprovalViewException : Xeption
    {
        public InvalidApprovalViewException(string message)
            : base(message)
        { }
    }
}
