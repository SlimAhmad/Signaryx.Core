// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Abstractions.SigningReminders
{
    /// <summary>A reminder to send to a person whose turn it is to sign.</summary>
    public class SigningReminder
    {
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid ParticipantId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        /// <summary>When the signing session expires, or null when it never does.</summary>
        public DateTimeOffset? ExpirationDate { get; set; }
    }
}
