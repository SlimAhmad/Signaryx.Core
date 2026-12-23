// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.DocuSeal.Models.Accounts
{
    public class DocuSealAccount
    {
        public string ApiKey { get; set; }

        /// <summary>
        /// Use https://api.docuseal.eu for accounts in Europe, or the address of your own server, such as
        /// https://sign.example.com/api.
        /// </summary>
        public string ApiAddress { get; set; } = "https://api.docuseal.com";

        /// <summary>
        /// Where people open DocuSeal's signing pages. Only needed when that is not the usual place for the API
        /// address, such as when your DocuSeal account has its own domain.
        /// </summary>
        public string SigningAddress { get; set; }

        /// <summary>The whole signing secret of the webhook, only needed when you receive webhooks.</summary>
        public string WebhookSecret { get; set; }
    }
}
