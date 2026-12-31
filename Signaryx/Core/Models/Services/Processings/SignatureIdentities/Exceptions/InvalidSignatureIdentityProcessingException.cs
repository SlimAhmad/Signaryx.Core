// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions
{
    public class InvalidSignatureIdentityProcessingException : Xeption
    {
        public InvalidSignatureIdentityProcessingException(string message)
            : base(message)
        { }
    }
}
