// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions
{
    internal class SignatureIdentityProcessingServiceException : Xeption
    {
        public SignatureIdentityProcessingServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
