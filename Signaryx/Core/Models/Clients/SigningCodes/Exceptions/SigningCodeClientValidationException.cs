// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningCodes.Exceptions
{
    public class SigningCodeClientValidationException : Xeption
    {
        public SigningCodeClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
