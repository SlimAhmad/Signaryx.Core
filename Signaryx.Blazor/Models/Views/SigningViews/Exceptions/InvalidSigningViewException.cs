// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.SigningViews.Exceptions
{
    internal class InvalidSigningViewException : Xeption
    {
        public InvalidSigningViewException(string message)
            : base(message)
        { }
    }
}
