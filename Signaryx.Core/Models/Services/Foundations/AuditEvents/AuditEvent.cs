// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.AuditEvents
{
    public class AuditEvent
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid? ParticipantId { get; set; }
        public int SequenceNumber { get; set; }
        public AuditEventType Type { get; set; }
        public string ActorId { get; set; }
        public string Detail { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public string DocumentHash { get; set; }
        public string PreviousHash { get; set; }
        public string Hash { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
