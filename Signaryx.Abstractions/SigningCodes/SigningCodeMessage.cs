// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Abstractions.SigningCodes
{
    /// <summary>A one-time code to send to a signer. Send the code only to this person.</summary>
    public class SigningCodeMessage
    {
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid ParticipantId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        /// <summary>The code. Never log it or store it.</summary>
        public string Code { get; set; }

        public DateTimeOffset ExpirationDate { get; set; }
    }
}
