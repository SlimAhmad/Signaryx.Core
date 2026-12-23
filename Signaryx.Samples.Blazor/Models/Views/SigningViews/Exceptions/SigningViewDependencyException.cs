// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.SigningViews.Exceptions
{
    public class SigningViewDependencyException : Xeption
    {
        public SigningViewDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
