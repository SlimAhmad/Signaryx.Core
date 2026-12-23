// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.SigningViews.Exceptions
{
    public class InvalidSigningViewException : Xeption
    {
        public InvalidSigningViewException(string message)
            : base(message)
        { }
    }
}
