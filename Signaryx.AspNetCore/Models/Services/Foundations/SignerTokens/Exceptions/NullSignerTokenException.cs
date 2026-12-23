// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions
{
    public class NullSignerTokenException : Xeption
    {
        public NullSignerTokenException(string message)
            : base(message)
        { }
    }
}
