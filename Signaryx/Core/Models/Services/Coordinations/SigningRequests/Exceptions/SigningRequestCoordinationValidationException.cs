// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions
{
    internal class SigningRequestCoordinationValidationException : Xeption
    {
        public SigningRequestCoordinationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
