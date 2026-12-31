// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningCodes.Exceptions
{
    public class SigningCodeClientServiceException : Xeption
    {
        public SigningCodeClientServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
