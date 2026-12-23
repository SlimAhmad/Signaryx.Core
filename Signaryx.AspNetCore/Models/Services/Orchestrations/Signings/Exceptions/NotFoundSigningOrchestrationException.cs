// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions
{
    public class NotFoundSigningOrchestrationException : Xeption
    {
        public NotFoundSigningOrchestrationException(string message)
            : base(message)
        { }
    }
}
