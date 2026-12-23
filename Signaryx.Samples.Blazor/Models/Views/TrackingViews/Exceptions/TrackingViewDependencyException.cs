// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions
{
    public class TrackingViewDependencyException : Xeption
    {
        public TrackingViewDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
