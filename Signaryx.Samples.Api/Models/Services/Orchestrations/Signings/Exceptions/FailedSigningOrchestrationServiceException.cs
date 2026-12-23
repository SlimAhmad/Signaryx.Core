// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions
{
    public class FailedSigningOrchestrationServiceException : Xeption
    {
        public FailedSigningOrchestrationServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
