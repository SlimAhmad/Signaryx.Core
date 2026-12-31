// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.ApprovalViews.Exceptions
{
    internal class InvalidApprovalViewException : Xeption
    {
        public InvalidApprovalViewException(string message)
            : base(message)
        { }
    }
}
