// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Foundations.SigningSessions.Exceptions
{
    public class SigningSessionValidationException : Xeption
    {
        public SigningSessionValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
