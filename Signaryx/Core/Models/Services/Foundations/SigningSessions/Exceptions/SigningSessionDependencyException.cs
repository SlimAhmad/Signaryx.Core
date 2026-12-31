// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions
{
    internal class SigningSessionDependencyException : Xeption
    {
        public SigningSessionDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
