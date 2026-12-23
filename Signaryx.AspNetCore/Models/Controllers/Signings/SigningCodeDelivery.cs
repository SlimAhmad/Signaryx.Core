// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.AspNetCore.Models.Controllers.Signings
{
    public class SigningCodeDelivery
    {
        /// <summary>When the code that was sent stops working.</summary>
        public DateTimeOffset ExpirationDate { get; set; }
    }
}
