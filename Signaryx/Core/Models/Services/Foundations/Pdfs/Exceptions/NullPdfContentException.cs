// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions
{
    public class NullPdfContentException : Xeption
    {
        public NullPdfContentException(string message)
            : base(message)
        { }
    }
}
