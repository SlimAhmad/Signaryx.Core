// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions
{
    internal class StampingOrchestrationServiceException : Xeption
    {
        public StampingOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
