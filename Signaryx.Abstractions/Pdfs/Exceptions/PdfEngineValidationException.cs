// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections;
using Xeptions;

namespace Signaryx.Abstractions.Pdfs.Exceptions
{
    public class PdfEngineValidationException : Xeption
    {
        public PdfEngineValidationException(string message, Xeption innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
