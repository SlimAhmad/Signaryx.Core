// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions
{
    public class InvalidSigningSessionProcessingException : Xeption
    {
        public InvalidSigningSessionProcessingException(string message)
            : base(message)
        { }
    }
}
