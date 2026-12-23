// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace Signaryx.Abstractions.SigningProviders
{
    /// <summary>A message that a signing vendor sent to the app over HTTP.</summary>
    public class SigningWebhook
    {
        /// <summary>The body exactly as it arrived. Any change breaks its signature.</summary>
        public string Body { get; set; }

        public Dictionary<string, string> Headers { get; set; }
    }
}
