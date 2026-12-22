// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions
{
    internal class SigningSessionProcessingValidationException : Xeption
    {
        public SigningSessionProcessingValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
