// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions
{
    internal class SigningCodeServiceException : Xeption
    {
        public SigningCodeServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
