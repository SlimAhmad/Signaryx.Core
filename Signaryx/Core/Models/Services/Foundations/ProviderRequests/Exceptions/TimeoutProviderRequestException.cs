// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions
{
    public class TimeoutProviderRequestException : Xeption
    {
        public TimeoutProviderRequestException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
