// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews
{
    public class TrackingView
    {
        public SigningSessionStatus Status { get; set; }
        public List<SignerTrackingView> Signers { get; set; } = [];
        public List<AuditEventView> AuditEvents { get; set; } = [];
    }
}
