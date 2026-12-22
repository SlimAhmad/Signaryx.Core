// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.Approvals
{
    public class Approval
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid DocumentId { get; set; }
        public string DocumentHash { get; set; }
        public Guid SignatureIdentityId { get; set; }
        public string ApproverId { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
    }
}
