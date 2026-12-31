// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions
{
    internal class SigningRequestCoordinationDependencyException : Xeption
    {
        public SigningRequestCoordinationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
