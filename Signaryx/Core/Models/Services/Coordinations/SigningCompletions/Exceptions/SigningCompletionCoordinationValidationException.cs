// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions
{
    internal class SigningCompletionCoordinationValidationException : Xeption
    {
        public SigningCompletionCoordinationValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
