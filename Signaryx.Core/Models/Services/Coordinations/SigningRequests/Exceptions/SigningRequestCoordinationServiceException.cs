// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions
{
    internal class SigningRequestCoordinationServiceException : Xeption
    {
        public SigningRequestCoordinationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
