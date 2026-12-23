// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.AspNetCore.Models.Controllers.Signings
{
    public class SigningPage
    {
        /// <summary>Where the signer signs. Whoever has this address can sign for them.</summary>
        public Uri Address { get; set; }
    }
}
