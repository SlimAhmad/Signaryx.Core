// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningSessions.Exceptions
{
    public class SigningSessionClientDependencyException : Xeption
    {
        public SigningSessionClientDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
