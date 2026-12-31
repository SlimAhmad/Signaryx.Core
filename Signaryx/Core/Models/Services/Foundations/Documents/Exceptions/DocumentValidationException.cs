// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Documents.Exceptions
{
    internal class DocumentValidationException : Xeption
    {
        public DocumentValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
