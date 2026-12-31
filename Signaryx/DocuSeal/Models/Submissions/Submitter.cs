// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.DocuSeal.Models.Submissions
{
    internal class Submitter
    {
        public long SubmissionId { get; set; }
        public string ExternalId { get; set; }
        public string Slug { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }
        public DateTimeOffset? DeclinedAt { get; set; }
    }
}
