// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Clients.SigningSessions.Exceptions
{
    public class SigningSessionClientValidationException : Xeption
    {
        public SigningSessionClientValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
