// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace Signaryx.Abstractions.SigningProviders
{
    /// <summary>What a signing vendor knows about a request now.</summary>
    public class SigningReport
    {
        public SigningReportStatus Status { get; set; }
        public List<SignerReport> Signers { get; set; }
    }
}
