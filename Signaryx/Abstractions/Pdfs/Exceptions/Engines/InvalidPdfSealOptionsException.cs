// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Abstractions.Pdfs.Exceptions.Engines
{
    public class InvalidPdfSealOptionsException : Xeption
    {
        public InvalidPdfSealOptionsException(string message)
            : base(message)
        { }
    }
}
