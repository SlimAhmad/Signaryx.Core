// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions
{
    public class InvalidPdfException : Xeption
    {
        public InvalidPdfException(string message)
            : base(message)
        { }
    }
}
