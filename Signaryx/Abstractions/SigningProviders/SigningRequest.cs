// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Signaryx.Abstractions.SigningProviders
{
    /// <summary>A document that a signing vendor sends to people to sign.</summary>
    public class SigningRequest
    {
        public Guid TenantId { get; set; }

        /// <summary>Unique for each request, so a provider can find a request it already sent.</summary>
        public Guid SigningSessionId { get; set; }

        public string DocumentName { get; set; }

        /// <summary>When the vendor stops accepting signatures, or null when it never does.</summary>
        public DateTimeOffset? ExpirationDate { get; set; }

        public List<SigningRequestSigner> Signers { get; set; }
    }
}
