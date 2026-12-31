// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions
{
    public class NotFoundSigningSessionException : Xeption
    {
        public NotFoundSigningSessionException(string message)
            : base(message)
        { }
    }
}
