// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.SigningSessions
{
    public class SigningSession
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid DocumentId { get; set; }
        public string DocumentHash { get; set; }
        public SigningSessionStatus Status { get; set; }
        public DateTimeOffset? ExpirationDate { get; set; }

        /// <summary>
        /// The signing vendor that handles this session, such as DocuSeal. Null when people sign in Signaryx.
        /// </summary>
        public string ProviderName { get; set; }

        public string CreatedBy { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }
    }
}
