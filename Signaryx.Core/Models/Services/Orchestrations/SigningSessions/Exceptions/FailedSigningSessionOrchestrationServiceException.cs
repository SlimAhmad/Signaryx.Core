// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions
{
    public class FailedSigningSessionOrchestrationServiceException : Xeption
    {
        public FailedSigningSessionOrchestrationServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
