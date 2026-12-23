// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.AspNetCore.Models.Controllers.Signings
{
    public class SignatureForm
    {
        /// <summary>The drawn signature, as a PNG or JPEG image of at most 1 MB.</summary>
        public byte[] Image { get; set; }
    }
}
