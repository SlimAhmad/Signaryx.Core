// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions
{
    public class DocumentPageServiceException : Xeption
    {
        public DocumentPageServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
