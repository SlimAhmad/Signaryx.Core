// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews.Exceptions
{
    public class SignedDocumentViewValidationException : Xeption
    {
        public SignedDocumentViewValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
