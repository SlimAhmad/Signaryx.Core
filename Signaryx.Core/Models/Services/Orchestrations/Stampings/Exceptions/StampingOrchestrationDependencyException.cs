// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions
{
    internal class StampingOrchestrationDependencyException : Xeption
    {
        public StampingOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
