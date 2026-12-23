// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews.Exceptions
{
    public class SignedDocumentViewServiceException : Xeption
    {
        public SignedDocumentViewServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
