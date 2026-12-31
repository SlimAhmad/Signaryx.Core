// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions
{
    public class InvalidSigningCompletionCoordinationException : Xeption
    {
        public InvalidSigningCompletionCoordinationException(string message)
            : base(message)
        { }
    }
}
