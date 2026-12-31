// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Signaryx.DocuSeal.Models.Submissions;

namespace Signaryx.DocuSeal.Models.Webhooks
{
    internal class WebhookData
    {
        public string ExternalId { get; set; }
        public List<Submitter> Submitters { get; set; }
    }
}
