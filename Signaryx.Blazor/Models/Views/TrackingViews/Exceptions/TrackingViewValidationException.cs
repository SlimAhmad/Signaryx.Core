// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.TrackingViews.Exceptions
{
    internal class TrackingViewValidationException : Xeption
    {
        public TrackingViewValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
