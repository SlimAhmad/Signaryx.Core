// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions
{
    internal class SigningSessionValidationException : Xeption
    {
        public SigningSessionValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
