// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace Signaryx.Abstractions.SigningCodes.Exceptions
{
    public class SigningCodeSenderValidationException : Xeption
    {
        public SigningCodeSenderValidationException(string message, Exception innerException = null)
            : base(message, innerException)
        { }
    }
}
