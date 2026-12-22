// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions
{
    public class SignatureIdentityClientValidationException : Xeption
    {
        public SignatureIdentityClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
