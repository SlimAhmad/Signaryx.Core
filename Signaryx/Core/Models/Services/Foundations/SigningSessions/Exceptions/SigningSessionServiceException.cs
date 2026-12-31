// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions
{
    internal class SigningSessionServiceException : Xeption
    {
        public SigningSessionServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
