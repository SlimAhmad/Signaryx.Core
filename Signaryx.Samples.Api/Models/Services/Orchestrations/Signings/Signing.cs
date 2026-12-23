// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Samples.Api.Models.Services.Orchestrations.Signings
{
    public class Signing
    {
        public Guid Id { get; set; }
        public SigningSessionStatus Status { get; set; }
        public DateTimeOffset? ExpirationDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }
    }
}
