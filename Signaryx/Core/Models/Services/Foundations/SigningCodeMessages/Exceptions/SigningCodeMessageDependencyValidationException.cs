// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions
{
    internal class SigningCodeMessageDependencyValidationException : Xeption
    {
        public SigningCodeMessageDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
