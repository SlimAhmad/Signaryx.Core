// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions
{
    public class NullSigningSessionProcessingException : Xeption
    {
        public NullSigningSessionProcessingException(string message)
            : base(message)
        { }
    }
}
