// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Blazor.Models.Views.TrackingViews
{
    public class AuditEventView
    {
        public int SequenceNumber { get; set; }
        public string Description { get; set; }
        public string ActorId { get; set; }
        public string Detail { get; set; }
        public string Hash { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
