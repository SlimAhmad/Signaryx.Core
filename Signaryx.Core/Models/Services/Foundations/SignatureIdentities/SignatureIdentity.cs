// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.SignatureIdentities
{
    public class SignatureIdentity
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public byte[] Image { get; set; }
        public DateTimeOffset EffectiveDate { get; set; }
        public DateTimeOffset? RevokedDate { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
