// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions
{
    internal class SignatureFieldServiceException : Xeption
    {
        public SignatureFieldServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
