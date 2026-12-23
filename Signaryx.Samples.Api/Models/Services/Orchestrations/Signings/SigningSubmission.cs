// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;

namespace Signaryx.Samples.Api.Models.Services.Orchestrations.Signings
{
    public class SigningSubmission
    {
        public Guid TenantId { get; set; }
        public string ActorId { get; set; }
        public string DocumentName { get; set; }
        public Stream Content { get; set; }

        /// <summary>They sign in this order.</summary>
        public List<Signer> Signers { get; set; }
    }
}
