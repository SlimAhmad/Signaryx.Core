// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningCodes.Exceptions
{
    public class SigningCodeClientDependencyException : Xeption
    {
        public SigningCodeClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
