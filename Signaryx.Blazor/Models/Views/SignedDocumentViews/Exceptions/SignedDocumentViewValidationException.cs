// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.SignedDocumentViews.Exceptions
{
    internal class SignedDocumentViewValidationException : Xeption
    {
        public SignedDocumentViewValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
