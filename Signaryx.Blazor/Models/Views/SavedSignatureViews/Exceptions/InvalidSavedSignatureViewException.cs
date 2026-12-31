// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions
{
    internal class InvalidSavedSignatureViewException : Xeption
    {
        public InvalidSavedSignatureViewException(string message)
            : base(message)
        { }
    }
}
