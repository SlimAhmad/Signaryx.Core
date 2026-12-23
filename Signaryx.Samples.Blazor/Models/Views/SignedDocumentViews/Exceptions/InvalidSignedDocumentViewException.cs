// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.SignedDocumentViews.Exceptions
{
    public class InvalidSignedDocumentViewException : Xeption
    {
        public InvalidSignedDocumentViewException(string message)
            : base(message)
        { }
    }
}
