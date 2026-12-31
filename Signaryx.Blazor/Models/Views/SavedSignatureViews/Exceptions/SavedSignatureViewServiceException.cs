// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions
{
    internal class SavedSignatureViewServiceException : Xeption
    {
        public SavedSignatureViewServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
