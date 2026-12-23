// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.Participants
{
    public class Participant
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int SigningOrder { get; set; }

        /// <summary>Whether this person must confirm a one-time code before they sign or decline.</summary>
        public bool RequiresCode { get; set; }

        /// <summary>When this person last confirmed a one-time code. Signaryx fills it in.</summary>
        public DateTimeOffset? ConfirmedDate { get; set; }

        /// <summary>When this person was last reminded to sign. Signaryx fills it in.</summary>
        public DateTimeOffset? RemindedDate { get; set; }

        public ParticipantStatus Status { get; set; }
        public DateTimeOffset? CompletedDate { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
