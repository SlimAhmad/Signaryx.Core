// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace Signaryx.Abstractions.SigningProviders.Exceptions
{
    public class SigningProviderValidationException : Xeption
    {
        public SigningProviderValidationException(string message, Exception innerException = null)
            : base(message, innerException)
        { }
    }
}
