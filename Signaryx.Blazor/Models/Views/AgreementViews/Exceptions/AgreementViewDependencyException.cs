// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.AgreementViews.Exceptions
{
    internal class AgreementViewDependencyException : Xeption
    {
        public AgreementViewDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
