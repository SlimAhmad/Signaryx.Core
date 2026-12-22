// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions
{
    public class FailedSigningCompletionCoordinationServiceException : Xeption
    {
        public FailedSigningCompletionCoordinationServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
