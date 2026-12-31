// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Blazor.Models.Views.SigningViews.Exceptions
{
    internal class FailedSigningViewServiceException : Xeption
    {
        public FailedSigningViewServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
