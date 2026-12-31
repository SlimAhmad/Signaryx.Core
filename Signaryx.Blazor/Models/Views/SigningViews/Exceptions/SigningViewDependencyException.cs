// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.SigningViews.Exceptions
{
    internal class SigningViewDependencyException : Xeption
    {
        public SigningViewDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
