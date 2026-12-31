// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace Signaryx.DocuSeal.Models.Exceptions
{
    public class FailedDocuSealException : Xeption
    {
        public FailedDocuSealException(string message)
            : base(message)
        { }

        public FailedDocuSealException(string message, Exception innerException)
            : base(message, innerException)
        { }
    }
}
