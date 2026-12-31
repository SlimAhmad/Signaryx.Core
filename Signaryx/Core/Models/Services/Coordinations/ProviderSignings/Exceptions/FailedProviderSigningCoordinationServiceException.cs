// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions
{
    public class FailedProviderSigningCoordinationServiceException : Xeption
    {
        public FailedProviderSigningCoordinationServiceException(
            string message,
            Exception innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
