// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions
{
    public class NullSignatureIdentityException : Xeption
    {
        public NullSignatureIdentityException(string message)
            : base(message)
        { }
    }
}
