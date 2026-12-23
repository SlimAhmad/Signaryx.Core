// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Claims;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;

namespace Signaryx.AspNetCore.Authentications
{
    internal static class ClaimsPrincipalExtensions
    {
        public const string TenantIdClaim = "signaryx:tenant_id";
        public const string SigningSessionIdClaim = "signaryx:signing_session_id";
        public const string ParticipantIdClaim = "signaryx:participant_id";

        public static Signer GetSigner(this ClaimsPrincipal principal)
        {
            return new Signer
            {
                TenantId = GetId(principal, TenantIdClaim),
                SigningSessionId = GetId(principal, SigningSessionIdClaim),
                ParticipantId = GetId(principal, ParticipantIdClaim)
            };
        }

        private static Guid GetId(ClaimsPrincipal principal, string claimType) =>
            Guid.Parse(principal.FindFirstValue(claimType));
    }
}
