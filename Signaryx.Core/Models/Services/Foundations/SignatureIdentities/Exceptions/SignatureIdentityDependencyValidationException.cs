// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions
{
    internal class SignatureIdentityDependencyValidationException : Xeption
    {
        public SignatureIdentityDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
