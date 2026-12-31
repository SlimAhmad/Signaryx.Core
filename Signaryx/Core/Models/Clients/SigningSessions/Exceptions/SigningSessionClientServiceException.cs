// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningSessions.Exceptions
{
    public class SigningSessionClientServiceException : Xeption
    {
        public SigningSessionClientServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
