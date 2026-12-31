// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Core.Models.Services.Foundations.ProviderRequests
{
    public class ProviderRequest
    {
        /// <summary>The id of the signing session, so a session is sent to a provider once.</summary>
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }
        public string ProviderName { get; set; }

        /// <summary>The provider's own id of the request. Null until the provider accepted it.</summary>
        public string Reference { get; set; }

        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset UpdatedDate { get; set; }
    }
}
