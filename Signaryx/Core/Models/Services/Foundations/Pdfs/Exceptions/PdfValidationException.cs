// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions
{
    internal class PdfValidationException : Xeption
    {
        public PdfValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
