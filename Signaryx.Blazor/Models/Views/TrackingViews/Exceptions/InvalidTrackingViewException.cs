// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.TrackingViews.Exceptions
{
    internal class InvalidTrackingViewException : Xeption
    {
        public InvalidTrackingViewException(string message)
            : base(message)
        { }
    }
}
