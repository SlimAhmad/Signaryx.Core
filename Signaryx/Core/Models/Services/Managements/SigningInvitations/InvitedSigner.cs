// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Signaryx.Core.Models.Services.Managements.SigningInvitations
{
    /// <summary>A person who is asked to sign.</summary>
    public class InvitedSigner
    {
        /// <summary>The id that the person gets as a participant of the signing session.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        /// <summary>People with the same number can sign at the same time. Lower numbers sign first.</summary>
        public int SigningOrder { get; set; } = 1;

        /// <summary>Whether this person must confirm a one-time code before they sign or decline.</summary>
        public bool RequiresCode { get; set; }

        /// <summary>Where this person's signature goes. Can be empty.</summary>
        public List<SignaturePlace> Places { get; set; } = [];
    }
}
