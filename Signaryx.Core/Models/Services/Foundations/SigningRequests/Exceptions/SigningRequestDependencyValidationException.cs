// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions
{
    internal class SigningRequestDependencyValidationException : Xeption
    {
        public SigningRequestDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
