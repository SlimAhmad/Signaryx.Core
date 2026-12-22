// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions
{
    internal class SignatureIdentityValidationException : Xeption
    {
        public SignatureIdentityValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
