// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions
{
    internal class SignatureIdentityProcessingDependencyException : Xeption
    {
        public SignatureIdentityProcessingDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
