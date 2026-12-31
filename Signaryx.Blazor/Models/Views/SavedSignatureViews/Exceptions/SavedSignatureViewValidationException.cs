// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions
{
    internal class SavedSignatureViewValidationException : Xeption
    {
        public SavedSignatureViewValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
