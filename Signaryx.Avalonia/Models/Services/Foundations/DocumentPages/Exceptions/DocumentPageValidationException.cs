// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions
{
    public class DocumentPageValidationException : Xeption
    {
        public DocumentPageValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
