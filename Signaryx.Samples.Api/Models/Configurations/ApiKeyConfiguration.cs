// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Api.Models.Configurations
{
    public class ApiKeyConfiguration
    {
        /// <summary>Callers send this in the X-Api-Key header. Without it, every call is refused.</summary>
        public string Key { get; set; }

        /// <summary>The tenant that the key belongs to. A real application keeps a key for each tenant.</summary>
        public Guid TenantId { get; set; }
    }
}
