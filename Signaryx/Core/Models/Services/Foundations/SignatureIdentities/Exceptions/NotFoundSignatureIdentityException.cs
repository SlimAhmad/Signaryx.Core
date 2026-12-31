// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions
{
    public class NotFoundSignatureIdentityException : Xeption
    {
        public NotFoundSignatureIdentityException(string message)
            : base(message)
        { }
    }
}
