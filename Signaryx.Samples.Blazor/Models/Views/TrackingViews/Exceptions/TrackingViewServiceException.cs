// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions
{
    public class TrackingViewServiceException : Xeption
    {
        public TrackingViewServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
