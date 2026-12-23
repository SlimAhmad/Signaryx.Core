// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.AspNetCore.Models.Controllers.Signings
{
    public class DeclineForm
    {
        /// <summary>Why the signer declines. The audit trail keeps it.</summary>
        public string Reason { get; set; }
    }
}
