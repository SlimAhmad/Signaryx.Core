// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions
{
    internal class PdfDependencyException : Xeption
    {
        public PdfDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
