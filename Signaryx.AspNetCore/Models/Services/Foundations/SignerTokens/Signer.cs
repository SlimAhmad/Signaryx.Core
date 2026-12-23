// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens
{
    /// <summary>The participant that a signer token belongs to.</summary>
    public class Signer
    {
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid ParticipantId { get; set; }
    }
}
