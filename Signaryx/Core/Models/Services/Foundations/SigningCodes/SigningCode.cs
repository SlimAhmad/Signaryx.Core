// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.SigningCodes
{
    public class SigningCode
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid SigningSessionId { get; set; }
        public Guid ParticipantId { get; set; }

        /// <summary>Counts the codes of one participant from 1, so that two requests cannot both send the next.</summary>
        public int SendNumber { get; set; }

        /// <summary>A salted hash of the code. The code itself is never stored.</summary>
        public string Hash { get; set; }

        public int FailedAttempts { get; set; }
        public SigningCodeStatus Status { get; set; }
        public DateTimeOffset? AttemptedDate { get; set; }
        public DateTimeOffset ExpirationDate { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
