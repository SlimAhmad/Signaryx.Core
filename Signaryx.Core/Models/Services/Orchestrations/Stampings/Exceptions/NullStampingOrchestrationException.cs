// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions
{
    public class NullStampingOrchestrationException : Xeption
    {
        public NullStampingOrchestrationException(string message)
            : base(message)
        { }
    }
}
