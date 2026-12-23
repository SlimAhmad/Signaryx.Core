// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions
{
    public class NullSigningOrchestrationException : Xeption
    {
        public NullSigningOrchestrationException(string message)
            : base(message)
        { }
    }
}
