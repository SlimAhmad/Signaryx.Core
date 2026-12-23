// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions
{
    public class FailedTrackingViewServiceException : Xeption
    {
        public FailedTrackingViewServiceException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
