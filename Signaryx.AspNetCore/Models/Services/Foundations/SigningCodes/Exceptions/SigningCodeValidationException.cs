// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions
{
    public class SigningCodeValidationException : Xeption
    {
        public SigningCodeValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
