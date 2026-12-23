// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.AspNetCore.Models.Services.Orchestrations.Signings
{
    /// <summary>What one participant may know about a signing session. It says nothing about the others.</summary>
    public class Signing
    {
        public Guid SigningSessionId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentContentType { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter<SigningSessionStatus>))]
        public SigningSessionStatus Status { get; set; }

        public DateTimeOffset? ExpirationDate { get; set; }

        /// <summary>
        /// The signing vendor that collects the signature. Null when people sign through these endpoints.
        /// </summary>
        public string ProviderName { get; set; }

        public string SignerName { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter<ParticipantStatus>))]
        public ParticipantStatus SignerStatus { get; set; }

        /// <summary>Whether this person can sign or decline now, through these endpoints.</summary>
        public bool IsTurn { get; set; }

        /// <summary>Whether this person must confirm a one-time code before they sign or decline.</summary>
        public bool RequiresCode { get; set; }

        /// <summary>When this person last confirmed a one-time code.</summary>
        public DateTimeOffset? ConfirmedDate { get; set; }

        /// <summary>Where this person's signature goes on the document. Empty when no place was chosen.</summary>
        public List<SigningField> Fields { get; set; } = [];
    }
}
