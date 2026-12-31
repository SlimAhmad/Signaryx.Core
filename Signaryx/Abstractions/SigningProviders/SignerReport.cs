// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Abstractions.SigningProviders
{
    public class SignerReport
    {
        public Guid ParticipantId { get; set; }

        /// <summary>When this person signed, or null when they did not.</summary>
        public DateTimeOffset? SignedDate { get; set; }

        /// <summary>When this person declined, or null when they did not.</summary>
        public DateTimeOffset? DeclinedDate { get; set; }
    }
}
