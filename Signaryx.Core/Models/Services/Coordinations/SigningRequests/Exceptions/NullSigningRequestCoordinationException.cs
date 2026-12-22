// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions
{
    public class NullSigningRequestCoordinationException : Xeption
    {
        public NullSigningRequestCoordinationException(string message)
            : base(message)
        { }
    }
}
