// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.AspNetCore.Authentications
{
    public static class SignerAuthentication
    {
        /// <summary>Reads the signer token from the Authorization header, as a bearer token.</summary>
        public const string SchemeName = "SignaryxSigner";

        /// <summary>Lets in only requests with a valid signer token.</summary>
        public const string PolicyName = "SignaryxSigner";
    }
}
