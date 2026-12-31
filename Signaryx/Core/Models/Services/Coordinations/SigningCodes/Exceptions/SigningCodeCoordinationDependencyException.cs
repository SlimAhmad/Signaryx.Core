// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions
{
    internal class SigningCodeCoordinationDependencyException : Xeption
    {
        public SigningCodeCoordinationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
