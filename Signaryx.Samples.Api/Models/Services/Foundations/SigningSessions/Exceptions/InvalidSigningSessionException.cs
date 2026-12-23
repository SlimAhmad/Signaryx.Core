// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Foundations.SigningSessions.Exceptions
{
    public class InvalidSigningSessionException : Xeption
    {
        public InvalidSigningSessionException(string message)
            : base(message)
        { }
    }
}
