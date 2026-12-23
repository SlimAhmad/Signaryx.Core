// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Orchestrations.SigningViews.Exceptions
{
    public class FailedSigningViewOrchestrationServiceException : Xeption
    {
        public FailedSigningViewOrchestrationServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
