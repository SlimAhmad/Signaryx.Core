// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews
{
    public class SignerTrackingView
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int SigningOrder { get; set; }
        public SignerTrackingStatus Status { get; set; }
        public DateTimeOffset? AnsweredDate { get; set; }
    }
}
