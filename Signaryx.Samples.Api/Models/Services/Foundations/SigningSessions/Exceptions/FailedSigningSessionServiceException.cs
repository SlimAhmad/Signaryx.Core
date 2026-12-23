// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Foundations.SigningSessions.Exceptions
{
    public class FailedSigningSessionServiceException : Xeption
    {
        public FailedSigningSessionServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
