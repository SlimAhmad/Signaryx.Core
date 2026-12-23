// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions
{
    public class DocumentPageDependencyValidationException : Xeption
    {
        public DocumentPageDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
