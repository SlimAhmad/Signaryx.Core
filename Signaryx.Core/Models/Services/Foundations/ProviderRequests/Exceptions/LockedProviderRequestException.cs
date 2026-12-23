// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions
{
    public class LockedProviderRequestException : Xeption
    {
        public LockedProviderRequestException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
