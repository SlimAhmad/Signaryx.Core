// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions
{
    public class InvalidSigningRequestCoordinationException : Xeption
    {
        public InvalidSigningRequestCoordinationException(string message)
            : base(message)
        { }
    }
}
