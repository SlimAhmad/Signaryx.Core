// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net.Http;
using Microsoft.Extensions.Logging;

namespace Signaryx.Avalonia.Models.Configurations
{
    /// <summary>Which signer this app shows, and where its API is.</summary>
    public class SigningConfiguration
    {
        /// <summary>
        /// The address of your API, which hosts the endpoints of Signaryx.AspNetCore. It must start with https,
        /// except on this device.
        /// </summary>
        public Uri ApiAddress { get; set; }

        /// <summary>
        /// The signer token that your API created for this person. Whoever has it can read the document and sign, so
        /// never log it.
        /// </summary>
        public string SignerToken { get; set; }

        /// <summary>
        /// Opens the page of a signing vendor in the browser, even if this device can show it inside the app.
        /// </summary>
        public bool UsesBrowser { get; set; }

        /// <summary>Sends the requests, for example through your own handlers. Leave it out to use a new one.</summary>
        public HttpClient HttpClient { get; set; }

        /// <summary>Receives errors. Leave it out to log nothing.</summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
