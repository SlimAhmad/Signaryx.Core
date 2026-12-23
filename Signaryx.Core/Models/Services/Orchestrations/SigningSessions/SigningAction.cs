// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Orchestrations.SigningSessions
{
    public class SigningAction
    {
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid? ParticipantId { get; set; }
        public string ActorId { get; set; }

        /// <summary>The signing vendor that reports this action. Signaryx fills it in.</summary>
        public string ProviderName { get; internal set; }

        public string Detail { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
    }
}
