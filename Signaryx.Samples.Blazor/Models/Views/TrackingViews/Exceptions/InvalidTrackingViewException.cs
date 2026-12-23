// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions
{
    public class InvalidTrackingViewException : Xeption
    {
        public InvalidTrackingViewException(string message)
            : base(message)
        { }
    }
}
