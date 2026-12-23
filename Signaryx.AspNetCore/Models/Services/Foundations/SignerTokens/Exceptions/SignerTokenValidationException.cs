// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions
{
    public class SignerTokenValidationException : Xeption
    {
        public SignerTokenValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
