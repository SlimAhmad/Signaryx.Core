// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;

namespace Signaryx.Avalonia.Models.Services.Foundations.Signings
{
    // What the API tells about the signing. Signaryx.AspNetCore holds the other side of this contract.
    internal class Signing
    {
        public string DocumentName { get; set; }
        public SigningStatus Status { get; set; }
        public DateTimeOffset? ExpirationDate { get; set; }
        public string ProviderName { get; set; }
        public string SignerName { get; set; }
        public SignerStatus SignerStatus { get; set; }
        public bool IsTurn { get; set; }
        public bool RequiresCode { get; set; }
        public DateTimeOffset? ConfirmedDate { get; set; }
        public List<SigningField> Fields { get; set; } = [];
    }
}
