// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions
{
    public class InvalidSignerTokenException : Xeption
    {
        public InvalidSignerTokenException(string message)
            : base(message)
        { }

        public InvalidSignerTokenException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
