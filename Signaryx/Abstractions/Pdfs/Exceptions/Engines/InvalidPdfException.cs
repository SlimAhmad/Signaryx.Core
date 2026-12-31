// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Abstractions.Pdfs.Exceptions.Engines
{
    public class InvalidPdfException : Xeption
    {
        public InvalidPdfException(string message)
            : base(message)
        { }

        public InvalidPdfException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
