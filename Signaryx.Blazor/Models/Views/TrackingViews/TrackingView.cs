// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Blazor.Models.Views.TrackingViews
{
    public class TrackingView
    {
        public string DocumentName { get; set; }

        /// <summary>The signing vendor, such as DocuSeal. Null when people sign in this application.</summary>
        public string ProviderName { get; set; }

        public DateTimeOffset? ExpirationDate { get; set; }
        public SigningSessionStatus Status { get; set; }
        public List<SignerTrackingView> Signers { get; set; } = [];
        public List<AuditEventView> AuditEvents { get; set; } = [];
    }
}
