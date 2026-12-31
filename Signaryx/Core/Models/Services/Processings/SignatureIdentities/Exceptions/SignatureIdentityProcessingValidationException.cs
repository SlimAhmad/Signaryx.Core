// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions
{
    internal class SignatureIdentityProcessingValidationException : Xeption
    {
        public SignatureIdentityProcessingValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
