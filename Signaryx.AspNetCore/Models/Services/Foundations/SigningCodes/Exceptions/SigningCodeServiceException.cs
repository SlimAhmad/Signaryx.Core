// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions
{
    public class SigningCodeServiceException : Xeption
    {
        public SigningCodeServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
