// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Claims;

namespace Signaryx.Samples.Api.Authentications
{
    public static class ClaimsPrincipalExtensions
    {
        public const string TenantIdClaim = "tenant_id";

        public static Guid GetTenantId(this ClaimsPrincipal user) =>
            Guid.TryParse(user.FindFirstValue(TenantIdClaim), out Guid tenantId) ? tenantId : Guid.Empty;

        public static string GetActorId(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
