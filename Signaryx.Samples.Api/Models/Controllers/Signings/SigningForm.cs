// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Models.Controllers.Signings
{
    public class SigningForm
    {
        public IFormFile File { get; set; }
        public List<Signer> Signers { get; set; }
    }
}
